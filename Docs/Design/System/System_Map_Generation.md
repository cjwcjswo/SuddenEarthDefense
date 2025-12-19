# [System] 맵 생성 및 관리 시스템 (Map Generation System)

## 1\. 개요 (Overview)

본 프로젝트는 확장성(멀티플레이, 스킨 시스템)을 위해 맵을 에디터에 정적으로 배치하지 않고, **프리팹(Prefab)과 스크립트를 활용하여 런타임에 동적으로 생성**하는 방식을 채택한다.

### 1.1 핵심 목표

  * **Dynamic Instantiation:** 게임 시작 시 플레이어 수만큼 맵을 생성하고 배치한다.
  * **Skin Support:** 플레이어가 선택한 스킨(프리팹)에 따라 외형을 교체하되, 논리적 좌표(Grid)는 동일하게 유지한다.
  * **Separation of Concerns:** 시각적 요소(Visual)와 논리적 데이터(Logic/Collider)를 분리하여 관리한다.

-----

## 2\. 아일랜드 아키텍처 (Islands Architecture)

멀티플레이어 환경에서 각 유저의 맵을 처리하는 공간 구성 방식이다.

### 2.1 배치 전략

  * **독립 공간:** 모든 플레이어는 유니티의 거대한 World Space 상에서 서로 멀리 떨어진 고유의 좌표(Island)를 할당받는다.
  * **오프셋(Offset):** `PlayerIndex`에 따라 X축으로 일정 거리만큼 띄워서 배치한다.
      * *공식:* `MapPosition = new Vector3(PlayerIndex * 200.0f, 0, 0);`
      * *예시:* P1(0,0,0), P2(200,0,0), P3(400,0,0)...

### 2.2 카메라 처리

  * 자신의 맵을 볼 때는 Main Camera가 해당 Island의 좌표로 이동한다.
  * 다른 플레이어의 맵(정찰)으로 이동 시, 씬 로딩 없이 카메라 좌표만 해당 Island로 순간 이동(Teleport)시킨다.

-----

## 3\. 프리팹 구조 (Prefab Structure)

아티스트(또는 레벨 디자이너)가 제작해야 하는 \*\*맵 프리팹(.prefab)\*\*의 계층 구조 정의이다.

```text
Map_Skin_Default (Prefab Root)
├── Visuals (눈에 보이는 장식)
│   ├── Floor_Mesh (바닥)
│   ├── Environment (나무, 물, 배경 등)
│   └── Lighting_Group (해당 맵 전용 라이트/VFX)
│
└── Anchors (논리적 좌표 생성을 위한 기준점 - Empty Objects)
    ├── FieldOrigin (필드 (0,0) 타일이 생성될 기준 위치)
    └── BenchOrigin (대기석 0번 슬롯이 생성될 기준 위치)
```

  * **Visuals:** 실제 게임 로직과 무관하며, 오직 렌더링을 담당한다.
  * **Anchors:** 스크립트가 타일(Collider)을 생성할 때 시작점으로 삼을 \*\*빈 오브젝트(Transform)\*\*이다. 스킨마다 바닥 모양이 조금 달라도, 이 Anchor 위치만 조절하면 로직은 완벽하게 호환된다.

-----

## 4\. 생성 프로세스 (Generation Logic)

게임 초기화 단계(`GameManager.Start`)에서 실행되는 로직이다.

### 4.1 생성 알고리즘 (Step-by-Step)

1.  **데이터 수신:** 서버로부터 참여 플레이어 수와 각자가 선택한 `MapSkinID`를 수신한다.
2.  **반복 생성:** 플레이어 수만큼 루프를 돈다.
    ```csharp
    for (int i = 0; i < playerCount; i++) {
        GenerateIsland(i, playerSkins[i]);
    }
    ```
3.  **프리팹 인스턴스화 (Visual Spawn):**
      * 계산된 Island 좌표에 해당 스킨 프리팹을 `Instantiate` 한다.
      * 생성된 객체에서 `Anchors/FieldOrigin`과 `Anchors/BenchOrigin`의 Transform을 캐싱한다.
4.  **논리 그리드 생성 (Logic Spawn):**
      * **Field Generation:**
          * `FieldOrigin` 위치를 기준으로 6x5 이중 반복문을 수행한다.
          * Hexagon 좌표 공식을 적용하여 `Tile` 객체(투명 콜라이더 포함)를 생성하고 `MapController` 배열에 저장한다.
      * **Bench Generation:**
          * `BenchOrigin` 위치를 기준으로 9번 반복한다.
          * Linear(일직선) 좌표 공식을 적용하여 `BenchSlot` 객체를 생성한다.

-----

## 5\. 좌표 계산 상세 (Coordinate Calculation)

스크립트(`MapGenerator.cs`)에서 수행할 좌표 계산 로직이다. 모든 좌표는 **Local Position**으로 계산 후, `MapRoot.position`을 더해 World Position으로 변환한다.

### 5.1 필드 (Hexagon Grid)

  * **기준:** `FieldOrigin.position`
  * **공식:**
    ```csharp
    // Row: z, Col: x
    float xPos = col * (hexSize * 1.5f);
    float zPos = row * (hexSize * sqrt(3));
    if (row % 2 != 0) xPos += (hexSize * 0.75f); // 홀수 행 오프셋
    ```

### 5.2 대기석 (Linear Bench)

  * **기준:** `BenchOrigin.position`
  * **공식:**
    ```csharp
    // index: 0 ~ 8
    float xPos = index * slotSpacing; // 슬롯 간격
    // BenchOrigin이 이미 좌측 끝 혹은 중앙으로 설정되어 있다고 가정
    ```

-----

## 6\. 데이터 모델 및 컴포넌트 (Components)

### 6.1 MapController (MonoBehaviour)

각 Island의 루트에 부착되어 해당 맵을 관리하는 매니저.

```csharp
public class MapController : MonoBehaviour
{
    public int OwnerPlayerID;
    public Tile[,] FieldTiles = new Tile[6, 5];
    public Tile[] BenchTiles = new Tile[9];

    // 좌표 -> 타일 반환 (Raycast Hit 시 사용)
    public Tile GetTileAt(Vector3 worldPos) { ... }
}
```

### 6.2 Tile (MonoBehaviour)

개별 타일/슬롯에 부착되는 스크립트.

```csharp
public class Tile : MonoBehaviour
{
    public int Row;    // 대기석은 -1
    public int Col;    // 대기석은 0~8 (Index)
    public Unit CurrentUnit; // 현재 이 위에 있는 유닛
    public bool IsOccupied => CurrentUnit != null;
}
```

-----

## 7\. 개발 체크리스트 (Action Plan)

  * **Art/Design:**
      * [ ] 기본 맵 프리팹(`Map_Default`) 제작.
      * [ ] `FieldOrigin`, `BenchOrigin` 빈 오브젝트 배치 및 위치 잡기.
  * **Programming:**
      * [ ] `MapGenerator` 스크립트 작성 (프리팹 로드 및 Instantiate).
      * [ ] Hexagon / Linear 좌표 계산 로직 구현.
      * [ ] 생성된 타일 위에 디버그용 큐브를 띄워 좌표가 정확한지 시각적 검증.
      * [ ] 멀티플레이 테스트 (2개 생성 시 겹치지 않는지 확인).