#[System] 필드 및 배치 시스템 (Field & Deployment System)##1. 개요 (Overview)필드(Grid Zone)는 플레이어가 보유한 유닛을 배치하여 몬스터 웨이브를 막아내는 실제 전투 공간이다.
직관적인 **4행 6열 직사각형(Rectangular) 그리드**로 구성되며, 플레이어는 드래그 앤 드롭을 통해 유닛을 전략적으로 배치할 수 있다.

---

##2. 그리드 명세 (Grid Specification)###2.1 맵 구조* **형태:** **직사각형 (Rectangular / Quad Grid)**
* *변경 사유:* 육각형 구조 대비 구현 복잡도를 낮추고, 직관적인 열/행 배치를 통해 유저 접근성을 높임.


* **크기:** **4행 x 6열** (총 24칸)
* 몬스터 이동 경로(Track)가 이 4x6 영역의 외곽을 감싸는 형태.


* **좌표계:** (Row, Col) 형태의 정직한 2차원 배열 인덱스.
* `Row`: 0 ~ 3 (세로, 4줄)
* `Col`: 0 ~ 5 (가로, 6줄)
* 별도의 오프셋(Offset) 없이 X, Z 축이 직각으로 교차함.



###2.2 타일 상태 (Tile State)* **Empty:** 유닛이 없는 빈 타일.
* **Occupied:** 유닛이 존재하는 타일.
* **Blocked:** 장애물 등으로 인해 배치 불가능한 타일.

---

##3. 조작 및 상호작용 (Interaction)###3.1 입력 방식 (Input)(이전과 동일: PC 마우스 / 모바일 터치 통합 처리)

###3.2 드래그 앤 드롭 로직 (Drag & Drop Logic)유저가 유닛을 조작할 때 명확한 **시각적 가이드**를 제공하는 것이 핵심이다.

1. **Lift (들기):**
* 유닛 모델이 Y축으로 상승하며 그림자 생성.
* **[가이드라인 활성화]:** 유닛을 클릭하는 순간, **4x6 전체 그리드의 경계선(Grid Lines)**이 은은하게 발광하여 배치 가능한 영역을 명확히 표시한다.


2. **Dragging (이동 중):**
* **타일 하이라이트:** 현재 커서 아래에 있는 타일(1칸)의 바닥 색상을 변경한다. (예: 녹색)
* **스냅 프리뷰(Ghost):** 유닛을 놓았을 때 배치될 위치에 반투명한 유닛 모델을 미리 보여준다.
* **유효성 검사:**
* **녹색:** 배치 가능.
* **빨간색:** 배치 불가능 (인구수 초과, 장애물 위).




3. **Drop (놓기):**
* 유효한 타일에 놓으면 서버로 패킷 전송 및 배치 확정.
* **[가이드라인 비활성화]:** 배치가 끝나면 그리드 경계선 표시를 끈다(Fade Out).



---

##4. 배치 규칙 (Placement Rules)(이전과 동일: 준비 단계 자유 배치, 전투 단계 배치 제한)

###4.1 필드 ↔ 대기석 이동* **배치 (Bench -> Field):** 인구수(Max Count) 제한 체크.
* **복귀 (Field -> Bench):** 대기석 빈 슬롯 체크.

###4.2 필드 내 이동 및 스왑* **Swap:** A 유닛을 B 유닛 위에 드롭하면 서로 위치 교환.

---

##5. 인구수 시스템 (Population Cap)* **최대 인구수:** 플레이어 레벨과 동일.
* **표시:** UI 상단에 `Current / Max` 표시.

---

##6. 데이터 구조 및 통신 (Technical Spec)###6.1 서버 데이터 모델 (C#)배열 크기가 변경되었으므로 수정 필요.

```csharp
public class PlayerInventory
{
    // 4행 6열 직사각형 그리드
    // Indexing: [Row, Col] -> [0~3, 0~5]
    public Unit[,] Grid = new Unit[4, 6]; 
    
    public int CurrentFieldCount => Grid.Cast<Unit>().Count(u => u != null);
}

```

###6.2 좌표 변환 유틸리티 (Shared.Logic)육각형 공식 제거 및 직사각형 공식 적용.

```csharp
public static class RectGridUtils
{
    // 그리드 인덱스 -> 월드 좌표 변환
    public static Vector3 GetWorldPosition(int row, int col, float tileSize, Vector3 originPos)
    {
        // Hex와 달리 오프셋 계산이 필요 없음
        float x = col * tileSize;
        float z = row * tileSize;
        
        // originPos는 그리드(0,0)의 시작점
        return originPos + new Vector3(x, 0, z);
    }

    // 월드 좌표 -> 그리드 인덱스 변환 (Raycast 없이 계산할 경우)
    public static (int row, int col) GetGridIndex(Vector3 hitPos, float tileSize, Vector3 originPos)
    {
        Vector3 localPos = hitPos - originPos;
        int col = Mathf.RoundToInt(localPos.x / tileSize);
        int row = Mathf.RoundToInt(localPos.z / tileSize);
        return (row, col);
    }
}

```

###6.3 패킷 설계 (Protobuf)동일 구조 사용. `target_index` 해석 방식만 변경됨.

```protobuf
message C_MoveUnit {
    int64 unit_uid = 1;
    int32 target_area = 2; // 0: Field, 1: Bench
    
    // Field Index: Row * 6 + Col (0 ~ 23)
    int32 target_index = 3; 
}

```

---

##7. 클라이언트 구현 가이드 (Unity)###7.1 타일맵 구축 (Visuals)* **Tile Prefab:** 정사각형 평면(Quad) 모델 사용.
* **Grid Lines:**
* 방법 A: 각 타일 테두리에 Line Renderer 사용.
* 방법 B (추천): **전체 4x6 영역을 덮는 하나의 텍스처(Grid Texture)**를 바닥에 깔고, 평소엔 `Alpha = 0`, 드래그 시 `Alpha = 0.5`로 변경하여 최적화.



###7.2 입력 처리* **Raycast:** 동일하게 사용.
* **Feedback:** `OnPointerDown` 이벤트 발생 시 `GridLinesController.Show()` 호출.

---

###📝 개발 체크리스트* [ ] **Data:** 서버/클라이언트 `Grid` 배열 크기를 `[4, 6]`으로 변경.
* [ ] **Logic:** 좌표 계산 로직을 `RectGridUtils`로 단순화.
* [ ] **Visual:** 사각형 타일 프리팹 제작 및 4x6 배치 테스트.
* [ ] **UX:** 유닛 드래그 시 **바닥에 격자무늬(가이드라인)가 나타나는 기능** 구현.
* [ ] **Offset:** 기존 Hex 로직의 홀수 행 오프셋 코드 제거 확인.