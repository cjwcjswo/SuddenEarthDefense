# [System] 대기석 시스템 (Bench System)

## 1\. 개요 (Overview)

대기석(Bench)은 플레이어가 상점에서 구매하거나 획득한 유닛을 전장(Grid)에 배치하기 전 임시로 보관하는 장소이다.
전투에 직접 참여하지 않으나 유닛 성장(합성)과 덱 구성(Build-up)을 위한 전략적 공간이다.

**[중요] 구현 방식**
본 시스템은 2D UI(Canvas)가 아닌 **3D 월드 좌표계(World Space)** 상에 물리적으로 구현된다. 따라서 필드(Field)와 동일한 렌더링 파이프라인과 물리 입력을 공유하며, 드래그 앤 드롭 시 별도의 좌표계 변환 없이 매끄러운 조작을 지원한다.

-----

## 2\. 기본 구성 (Configuration)

### 2.1 슬롯 데이터 구조

  * **슬롯 개수:** 고정 **9칸** (1열 9행).
  * **인덱스:** 0 \~ 8번 인덱스로 서버와 클라이언트가 위치를 동기화한다.
      * *데이터 처리:* 전장(Grid) 인덱스가 0\~29를 사용한다면, 대기석은 `GridIndex = -1` 등으로 구분하고 별도의 `BenchIndex(0~8)` 필드로 관리한다.

### 2.2 상태 구분

  * **Empty:** 유닛이 없는 빈 슬롯.
  * **Occupied:** 유닛이 배치된 슬롯.
  * **Locked:** (확장 고려) 특정 효과로 인해 사용 불가능한 슬롯.

### 2.3 물리적 배치 구조 (Physical Layout)

  * **월드 좌표계 (World Space):**
      * 대기석은 필드(Grid)의 하단(Z축 음의 방향)에 위치하는 \*\*'특수한 타일들의 집합'\*\*으로 간주한다.
      * 필드 타일과 동일한 3D 오브젝트(혹은 타일맵)를 사용하되, 시각적으로 구분되도록 바닥 텍스처나 높낮이(Y축)를 다르게 설정한다.
  * **아일랜드 구조 (Islands Architecture):**
      * 멀티플레이 시 각 플레이어는 서로 다른 월드 좌표(예: P1은 (0,0,0), P2는 (200,0,0))에 자신만의 **[필드+대기석]** 세트를 가진다.
      * 대기석의 좌표는 `MapRootPosition + BenchOffset` 으로 계산된다.

-----

## 3\. 핵심 규칙 (Core Rules)

### 3.1 유닛 구매 및 획득 (Inbound)

  * **상점 구매:** 상점에서 유닛 구매 시, 대기석의 **가장 앞쪽(0번부터 순차 탐색)** 빈 슬롯에 해당하는 **월드 좌표**에 유닛을 소환(Spawn)한다.
  * **예외 처리 (Full):**
      * 대기석 9칸이 모두 꽉 찼을 경우 구매를 차단한다.
      * 단, \*\*유닛 성장(Merge)\*\*이 가능한 경우에는 구매를 허용하며, 이 경우 대기석이 아닌 필드 혹은 합쳐질 유닛의 위치에서 합성이 진행된다. (상세: `System_Unit_Growth_Merge.md`)

### 3.2 유닛 배치 및 이동 (Move & Swap)

  * **입력 방식 (Physics Raycast):**
      * UI 이벤트가 아닌, 카메라에서 발사하는 **Raycast**를 통해 대기석 슬롯의 콜라이더(Collider)를 감지한다.
  * **Drag & Drop:**
      * **Case A (빈 슬롯):** 해당 슬롯의 중심 좌표(Vector3)로 유닛 이동.
      * **Case B (Swap):** 드래그한 유닛(Source)과 목표 유닛(Target)의 논리적 인덱스와 물리적 위치를 교환.
      * **Case C (Field ↔ Bench):**
          * 대기석과 필드는 모두 월드 좌표계이므로, 드래그 중 영역을 벗어나는 처리가 불필요하며 자연스럽게 이동 가능하다.

### 3.3 판매 (Sell)

  * **조작:** 유닛을 드래그하여 상점 영역(UI)이나 맵 밖으로 드롭한다.
  * **구현:** 3D 월드 상의 유닛을 2D UI 영역에 드롭하는 판정이 필요하므로, `WorldToScreenPoint` 변환 혹은 별도의 3D 판매 구역(쓰레기통 오브젝트 등)을 배치하여 처리한다.

-----

## 4\. 유닛 성장 연동 (Growth Integration)

대기석은 유닛 합성이 일어나는 주요 공간이다.
유닛이 대기석 슬롯에 안착(Snap)하는 순간, 시스템은 즉시 합성을 시도한다.

> ⚠️ **상세 합성 알고리즘은 `System_Unit_Growth_Merge.md` 문서를 따른다.**

  * **배치 시 체크:** 유닛을 놓는 순간(OnPointerUp), `Shared.Logic`의 `TryMerge()`를 호출한다.
  * **우선순위:** 대기석 유닛 2개 + 필드 유닛 1개가 합쳐질 경우, 최종 유닛은 \*\*필드(전장)\*\*에 남는다.

-----

## 5\. 데이터 구조 및 통신 (Technical Spec)

### 5.1 좌표 변환 유틸리티 (Coordinate Helper)

`Shared.Logic` 혹은 클라이언트 유틸리티 클래스.

```csharp
public static class MapUtils 
{
    // 대기석 슬롯의 로컬 좌표 계산 (MapRoot 기준)
    public static Vector3 GetBenchPosition(int slotIndex, float slotSpacing)
    {
        // 예: 맵 중앙 하단에 1열로 배치
        float startX = -((9 * slotSpacing) / 2.0f) + (slotSpacing / 2.0f);
        float x = startX + (slotIndex * slotSpacing);
        float z = -5.0f; // 필드보다 아래쪽
        return new Vector3(x, 0, z);
    }
}
```

### 5.2 서버 데이터 모델 (Server Model)

```csharp
public class PlayerInventory
{
    public Unit[] Bench = new Unit[9]; // 0~8 Index
    
    // 빈 슬롯 찾기
    public int GetEmptyBenchIndex()
    {
        for(int i=0; i<9; i++)
        {
            if(Bench[i] == null) return i;
        }
        return -1; // Full
    }
}
```

-----

## 6\. 클라이언트 UI/UX 요구사항

### 6.1 상호작용 피드백 (Interaction)

1.  **슬롯 하이라이트 (Hover):**
      * 유닛을 드래그하여 대기석 슬롯 위로 가져갔을 때(Raycast Hit), 해당 슬롯 바닥의 머터리얼 색상을 변경하거나 발광(Emission) 효과를 준다.
2.  **자석 효과 (Snap):**
      * 드롭 시 정확한 좌표가 아니더라도, 일정 반경 내에 들어오면 해당 슬롯의 중심점(`GetBenchPosition`)으로 유닛을 부드럽게 이동(Lerp)시킨다.

### 6.2 동기화 보간 (Interpolation)

  * **Swap 연출:** 유닛 위치 교환 시 순간이동이 아닌, 서로의 위치로 빠르게 이동하는 애니메이션을 재생한다. 이때 `LocalPosition`이 아닌 `WorldPosition` 기준으로 보간한다.

-----

### 📝 개발 체크리스트

  - [ ] **Scene 구성:** 필드 하단에 대기석용 3D 타일/슬롯 9개 배치.
  - [ ] **좌표계:** `BenchIndex(0~8)`를 `Vector3`로 변환하는 헬퍼 함수 구현.
  - [ ] **Input:** 마우스 Raycast가 필드 타일과 대기석 슬롯을 모두 정확히 감지하는지 테스트.
  - [ ] **Multiplayer:** 플레이어 2의 맵(Offset 좌표)에서도 대기석 좌표가 올바르게 계산되는지 확인.