# 실전 MainGame Scene 구축 가이드

이 가이드는 `Test` 환경이 아닌, 실제 게임 로직(`GameManager`)을 기반으로 동작하는 `MainGame` 씬을 구축하는 방법을 설명합니다.

## 목차
1. [씬 생성 및 기본 설정](#1-씬-생성-및-기본-설정)
2. [TilePrefab 생성](#2-tileprefab-생성)
3. [Core 시스템 설정](#3-core-시스템-설정)
4. [필드(Field) 시스템 설정](#4-필드field-시스템-설정)
5. [UI 시스템 설정](#5-ui-시스템-설정)
   - [LevelUI](#52-levelui-패널-생성)
   - [ShopUI](#59-shopui-설정)
   - [BenchUI](#510-benchui-설정)
   - [SellZoneUI](#511-sellzoneui-설정)
6. [입력 시스템 설정](#6-입력-시스템-설정)
7. [Resources 폴더 및 데이터 파일 설정](#7-resources-폴더-및-데이터-파일-설정)
8. [게임 플레이 흐름](#8-게임-플레이-흐름)

---

## 1. 씬 생성 및 기본 설정

### 1.1 새 씬 생성

1. Unity 에디터에서 `File > New Scene` 선택
2. `Basic (Built-in)` 또는 `URP` 템플릿 선택 (프로젝트 설정에 따라)
3. `File > Save As`로 저장
   - 경로: `Assets/_Project/Scenes/MainGame.unity`
   - 파일명: `MainGame`

### 1.2 카메라 설정

1. **Hierarchy에서 Main Camera 선택**
2. **Transform 설정**:
   - Position: `X: 5, Y: 8, Z: -5`
   - Rotation: `X: 50, Y: 0, Z: 0`
   - Scale: `X: 1, Y: 1, Z: 1`
3. **Camera 컴포넌트 설정**:
   - Projection: `Perspective`
   - Field of View: `60`
   - Clipping Planes: `Near: 0.3, Far: 1000`
4. **URP 사용 시 추가 설정**:
   - Inspector에서 `Add Component` 클릭
   - `Universal Additional Camera Data` 검색 후 추가
   - 이 컴포넌트가 없으면 URP 관련 경고가 발생합니다

### 1.3 라이팅 설정

1. **Directional Light 추가**:
   - Hierarchy에서 우클릭 > `Light > Directional Light`
   - Transform 설정:
     - Rotation: `X: 50, Y: -30, Z: 0` (자연스러운 조명 각도)
   - Light 컴포넌트:
     - Intensity: `1`
     - Color: `White` (기본값)

2. **환경 설정 (선택사항)**:
   - `Window > Rendering > Lighting` 열기
   - Environment Lighting 설정 (필요시)

---

## 2. TilePrefab 생성

### 2.1 육각형 타일 모델 생성

1. **3D 오브젝트 생성**:
   - Hierarchy에서 우클릭 > `3D Object > Cylinder` 선택
   - 이름을 `HexTile`로 변경

2. **육각형 모양 만들기**:
   - Transform 설정:
     - Position: `(0, 0, 0)`
     - Rotation: `(0, 0, 0)`
     - Scale: `X: 1, Y: 0.1, Z: 1` (얇은 원판 형태)
   - **참고**: Unity의 기본 Cylinder는 원통형입니다. 육각형 타일을 만들려면:
     - 외부 3D 모델링 툴(Blender 등)에서 육각형 타일 모델 제작 후 Import
     - 또는 Unity Asset Store에서 Hexagon 타일 프리팹 다운로드
     - 또는 ProBuilder 같은 Unity 확장 도구 사용

### 2.2 Collider 추가

1. **HexTile 선택**
2. **Collider 확인/추가**:
   - Inspector에서 `Mesh Collider` 또는 `Box Collider` 확인
   - 없으면 `Add Component > Physics > Mesh Collider` 추가
   - Mesh Collider 설정:
     - Mesh: `HexTile`의 메시 자동 할당
     - Convex: `체크 해제` (정적 오브젝트이므로)

### 2.3 Material 및 색상 설정

1. **Material 생성**:
   - `Assets/_Project/Art/Materials/` 폴더 생성 (없으면)
   - 우클릭 > `Create > Material`
   - 이름: `TileMaterial`

2. **Material 설정**:
   - Albedo 색상: `회색 계열` (예: `RGB: 150, 150, 150`)
   - **Shader**: `Universal Render Pipeline/Lit` 선택
     - Material Inspector 상단의 `Shader` 드롭다운에서 선택
   - Metallic: `0`
   - Smoothness: `0.3`

3. **Material 적용**:
   - `HexTile` 선택
   - Inspector의 Mesh Renderer에서 `Materials` 배열에 `TileMaterial` 드래그 앤 드롭

### 2.4 Layer 설정

1. **Layer 생성**:
   - Unity 상단 메뉴 `Edit > Project Settings` 열기
   - `Tags and Layers` 선택
   - `Layers` 섹션에서 빈 슬롯 찾기 (예: User Layer 6)
   - 이름 입력: `Tile`

2. **HexTile Layer 설정**:
   - `HexTile` 선택
   - Inspector 상단 `Layer` 드롭다운에서 `Tile` 선택

### 2.5 프리팹으로 저장

1. **Prefabs 폴더 확인**:
   - `Assets/_Project/Prefabs/` 폴더가 있는지 확인 (없으면 생성)

2. **프리팹 생성**:
   - Hierarchy에서 `HexTile`을 `Assets/_Project/Prefabs/` 폴더로 드래그
   - 프리팹 이름: `HexTilePrefab`
   - 프리팹이 생성되면 Hierarchy의 `HexTile`은 삭제해도 됩니다 (프리팹은 보존됨)

---

## 3. Core 시스템 설정

### 3.1 GameManager 생성

1. **GameObject 생성**:
   - Hierarchy에서 우클릭 > `Create Empty`
   - 이름: `GameManager`

2. **스크립트 추가**:
   - `GameManager` 선택
   - Inspector에서 `Add Component` 클릭
   - `GameManager` 검색 후 선택 (또는 드래그 앤 드롭)

3. **Settings 설정**:
   - Initial Gold: `10`
   - Initial Level: `3`

### 3.2 Resources 폴더 및 데이터 파일 준비

**참고**: Resources 폴더 설정은 [7. Resources 폴더 및 데이터 파일 설정](#7-resources-폴더-및-데이터-파일-설정) 섹션에서 상세히 설명합니다.

1. **Resources 폴더 생성**:
   - `Assets/Resources/` 폴더 생성 (없으면)

2. **JSON 파일 복사**:
   - `Common/SuddenEarthDefense.Common/Data/LevelData.json` 파일을 찾아서
   - `Assets/Resources/LevelData.txt`로 복사 (확장자를 `.txt`로 변경)
   - `UnitTable.json`도 `Assets/Resources/UnitTable.txt`로 복사

**중요**: Unity는 `.json` 확장자를 자동으로 인식하지 않을 수 있으므로 `.txt` 확장자를 사용하거나, Unity가 TextAsset으로 인식하도록 설정해야 합니다.

---

## 4. 필드(Field) 시스템 설정

### 4.1 FieldManager 생성

1. **GameObject 생성**:
   - Hierarchy에서 우클릭 > `Create Empty`
   - 이름: `FieldManager`
   - Position: `(0, 0, 0)` (원점에 배치)

2. **스크립트 추가**:
   - `FieldManager` 선택
   - Inspector에서 `Add Component > FieldManager` 추가

### 4.2 Grid Parent 설정

1. **Grid Parent 할당**:
   - `FieldManager`의 Inspector에서
   - `Grid Parent` 필드에 `FieldManager` 자신을 드래그 앤 드롭
   - 또는 Hierarchy에서 `FieldManager`를 드래그하여 할당

### 4.3 Tile Prefab 할당

1. **프리팹 할당**:
   - `FieldManager` Inspector의 `Grid Settings` 섹션
   - `Tile Prefab` 필드에 `Assets/_Project/Prefabs/HexTilePrefab` 드래그 앤 드롭
   - 또는 원형 버튼을 클릭하여 프리팹 선택

2. **Hex Size 설정**:
   - `Hex Size`: `1` (타일 프리팹의 크기에 맞춰 조정)
   - 타일이 겹치거나 너무 멀리 떨어져 있으면 이 값을 조정

### 4.4 Unit Container 생성

1. **빈 GameObject 생성**:
   - Hierarchy에서 우클릭 > `Create Empty`
   - 이름: `UnitContainer`
   - `FieldManager`의 자식으로 만들기 (드래그 앤 드롭)

2. **Transform 설정**:
   - Position: `(0, 0.5, 0)` (타일 위에 유닛이 표시되도록 Y축 오프셋)
   - Rotation: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

3. **FieldManager에 할당**:
   - `FieldManager` Inspector의 `Unit Visualization` 섹션
   - `Unit Container` 필드에 `UnitContainer` 드래그 앤 드롭

### 4.5 Unit Prefab 준비

1. **기본 유닛 프리팹 생성**:
   - Hierarchy에서 우클릭 > `3D Object > Capsule` 선택
   - 이름: `UnitBase`
   - Scale: `(0.8, 0.8, 0.8)`
   - Material 적용 (유닛 색상)

2. **UnitView 컴포넌트 추가**:
   - `UnitBase` 선택
   - `Add Component` > `UnitView` 추가
   - `References`:
     - Renderer: Capsule의 `Mesh Renderer` 할당
     - Star Level Text: (선택) 3D TextMeshPro 객체를 자식으로 추가하여 할당

3. **프리팹으로 저장**:
   - `UnitBase`를 `Assets/_Project/Prefabs/UnitPrefab`으로 드래그
   - Hierarchy에서 원본 삭제

4. **FieldManager에 할당**:
   - `FieldManager` Inspector의 `Unit Prefab` 필드에 `UnitPrefab` 할당

---

## 5. UI 시스템 설정

### 5.1 Canvas 생성 및 설정

1. **Canvas 생성**:
   - Hierarchy에서 우클릭 > `UI > Canvas`
   - 자동으로 `EventSystem`도 생성됩니다

2. **Canvas 컴포넌트 설정**:
   - `Canvas` 선택
   - Render Mode: `Screen Space - Overlay` (기본값)
   - Canvas Scaler 설정:
     - UI Scale Mode: `Scale With Screen Size` 선택
     - Reference Resolution: `X: 1920, Y: 1080` (Full HD 기준)
     - Screen Match Mode: `Match Width Or Height`
     - Match: `0.5` (가로세로 균형)
   - Graphic Raycaster: 기본 설정 유지

3. **EventSystem 확인**:
   - Hierarchy에 `EventSystem`이 자동 생성되었는지 확인
   - 없으면 우클릭 > `UI > Event System` 추가

### 5.2 LevelUI 패널 생성

1. **LevelPanel 생성**:
   - Hierarchy에서 `Canvas` 선택
   - 우클릭 > `UI > Panel`
   - 이름: `LevelPanel`

2. **Panel 위치 및 크기 설정**:
   - Rect Transform 설정:
     - Anchor: `Top Left` (상단 왼쪽)
     - Position: `X: 150, Y: -100`
     - Width: `300`
     - Height: `200`
   - Image 컴포넌트 (선택사항):
     - Color: `반투명 검정` (예: `RGBA: 0, 0, 0, 150`)

### 5.3 Level Text 생성

1. **TextMeshProUGUI 생성**:
   - `LevelPanel` 선택
   - 우클릭 > `UI > Text - TextMeshPro`
   - 이름: `LevelText`

2. **설정**:
   - Text: `Lv. 3`
   - Font Size: `32`
   - Color: `White`

3. **LevelUI에 할당**:
   - `LevelPanel`에 `LevelUI.cs` 컴포넌트 추가
   - `Level Text` 필드에 `LevelText` 드래그 앤 드롭

### 5.4 XP Text 생성

1. **TextMeshProUGUI 생성**:
   - `LevelPanel` 선택
   - 우클릭 > `UI > Text - TextMeshPro`
   - 이름: `XpText`

2. **설정**:
   - Text: `0 / 4`
   - Font Size: `20`
   - Color: `White`

3. **LevelUI에 할당**:
   - `LevelUI` 컴포넌트의 `Xp Text` 필드에 할당

### 5.5 XP Slider 생성

1. **Slider 생성**:
   - `LevelPanel` 선택
   - 우클릭 > `UI > Slider`
   - 이름: `XpSlider`

2. **LevelUI에 할당**:
   - `LevelUI` 컴포넌트의 `Xp Slider` 필드에 할당

### 5.6 Buy XP Button 생성

1. **Button 생성**:
   - `LevelPanel` 선택
   - 우클릭 > `UI > Button - TextMeshPro`
   - 이름: `BuyXpButton`

2. **Cost Text 생성**:
   - `BuyXpButton` 하위에 TextMeshProUGUI 추가
   - 이름: `BuyXpCostText`
   - Text: `4G`

3. **LevelUI에 할당**:
   - `Buy Xp Button` 필드에 `BuyXpButton` 할당
   - `Buy Xp Cost Text` 필드에 `BuyXpCostText` 할당

### 5.7 LevelUI 컴포넌트 최종 설정

1. **LevelUI 컴포넌트 확인**:
   - `LevelPanel` 선택
   - Inspector에서 `LevelUI` 컴포넌트 확인
   - 모든 필드가 올바르게 할당되었는지 확인

### 5.9 ShopUI 설정

#### 5.9.1 ShopPanel 생성

1. **Panel 생성**:
   - Hierarchy에서 `Canvas` 선택
   - 우클릭 > `UI > Panel`
   - 이름: `ShopPanel`

2. **Panel 위치 및 크기 설정**:
   - Rect Transform 설정:
     - Anchor: `Bottom Center` (하단 중앙)
     - Position: `X: 0, Y: 50` (하단에서 50픽셀 위)
     - Width: `1200`
     - Height: `200`
   - Image 컴포넌트:
     - Color: `반투명 검정` (예: `RGBA: 0, 0, 0, 200`)

3. **ShopUI 컴포넌트 추가**:
   - `ShopPanel` 선택
   - Inspector에서 `Add Component > ShopUI` 추가

#### 5.9.2 ShopCardUI 생성 (5개)

1. **Horizontal Layout Group 추가**:
   - `ShopPanel` 선택
   - 우클릭 > `UI > Horizontal Layout Group`
   - 이름: `CardContainer`
   - Horizontal Layout Group 설정:
     - Spacing: `10` (카드 간 간격)
     - Child Alignment: `Middle Center`
     - Child Control Size: `Width` 체크, `Height` 체크
     - Child Force Expand: `Width` 체크 해제, `Height` 체크 해제
   - Rect Transform 설정:
     - Anchor: `Stretch Stretch` (부모 전체)
     - Left, Right, Top, Bottom: 모두 `10` (여백)

2. **ShopCardUI 프리팹 생성 (첫 번째 카드)**:
   - `CardContainer` 선택
   - 우클릭 > `UI > Panel`
   - 이름: `ShopCard_0`
   - Rect Transform 설정:
     - Width: `200`
     - Height: `180`
   - `ShopCardUI.cs` 컴포넌트 추가

3. **ShopCardUI 내부 구조 생성**:
   - `ShopCard_0` 선택
   - **Background Image**:
     - `ShopCard_0`의 Image 컴포넌트 사용
     - Color: `회색` (예: `RGB: 100, 100, 100`)
   - **Unit Icon Image** (선택사항):
     - `ShopCard_0` 하위에 `UI > Image` 생성
     - 이름: `UnitIcon`
     - Rect Transform:
       - Anchor: `Top Center`
       - Position: `X: 0, Y: -30`
       - Width: `100`, Height: `100`
     - Color: `흰색` (플레이스홀더)
   - **Name Text**:
     - `ShopCard_0` 하위에 `UI > Text - TextMeshPro` 생성
     - 이름: `NameText`
     - Rect Transform:
       - Anchor: `Top Center`
       - Position: `X: 0, Y: -80`
       - Width: `180`, Height: `30`
     - Text 설정:
       - Text: `유닛 이름`
       - Font Size: `20`
       - Alignment: `Center`
       - Color: `White`
   - **Cost Text**:
     - `ShopCard_0` 하위에 `UI > Text - TextMeshPro` 생성
     - 이름: `CostText`
     - Rect Transform:
       - Anchor: `Bottom Center`
       - Position: `X: 0, Y: 20`
       - Width: `180`, Height: `25`
     - Text 설정:
       - Text: `1G`
       - Font Size: `18`
       - Alignment: `Center`
       - Color: `Yellow`
   - **Buy Button**:
     - `ShopCard_0` 하위에 `UI > Button - TextMeshPro` 생성
     - 이름: `BuyButton`
     - Rect Transform:
       - Anchor: `Bottom Center`
       - Position: `X: 0, Y: -10`
       - Width: `160`, Height: `30`
     - Button Text 설정:
       - Text: `구매`
       - Font Size: `16`
   - **Owned Indicator** (선택사항):
     - `ShopCard_0` 하위에 `UI > Image` 생성
     - 이름: `OwnedIndicator`
     - Rect Transform:
       - Anchor: `Top Right`
       - Position: `X: -10, Y: -10`
       - Width: `30`, Height: `30`
     - Color: `녹색` (예: `RGB: 0, 255, 0`)
     - Image Type: `Filled`, Fill Method: `Radial 360`
     - 기본적으로 비활성화 (체크 해제)

4. **ShopCardUI 컴포넌트 할당**:
   - `ShopCard_0` 선택
   - Inspector의 `ShopCardUI` 컴포넌트에서:
     - Background Image: `ShopCard_0`의 Image 드래그
     - Unit Icon Image: `UnitIcon` 드래그 (선택사항)
     - Name Text: `NameText` 드래그
     - Cost Text: `CostText` 드래그
     - Buy Button: `BuyButton` 드래그
     - Owned Indicator: `OwnedIndicator` 드래그 (선택사항)

5. **나머지 4개 카드 생성**:
   - `ShopCard_0`을 복사하여 `ShopCard_1`, `ShopCard_2`, `ShopCard_3`, `ShopCard_4` 생성
   - 또는 `ShopCard_0`을 프리팹으로 저장 후 4개 더 생성
   - 각 카드의 이름만 변경

6. **ShopUI에 카드 할당**:
   - `ShopPanel` 선택
   - Inspector의 `ShopUI` 컴포넌트에서:
     - `Shop Cards` 배열 크기를 `5`로 설정
     - 각 슬롯에 `ShopCard_0` ~ `ShopCard_4` 순서대로 드래그 앤 드롭

#### 5.9.3 기능 버튼 생성

1. **Reroll Button 생성**:
   - `ShopPanel` 선택
   - 우클릭 > `UI > Button - TextMeshPro`
   - 이름: `RerollButton`
   - Rect Transform 설정:
     - Anchor: `Top Right`
     - Position: `X: -150, Y: -20`
     - Width: `120`, Height: `40`
   - Button Text 설정:
     - Text: `리롤 (D)`
     - Font Size: `18`
   - **Reroll Cost Text 생성**:
     - `RerollButton` 하위에 `UI > Text - TextMeshPro` 추가
     - 이름: `RerollCostText`
     - Rect Transform:
       - Anchor: `Bottom Center`
       - Position: `X: 0, Y: -25`
       - Width: `120`, Height: `20`
     - Text: `2G`
     - Font Size: `14`
     - Color: `Yellow`

2. **Buy XP Button 생성**:
   - `ShopPanel` 선택
   - 우클릭 > `UI > Button - TextMeshPro`
   - 이름: `BuyXpButton`
   - Rect Transform 설정:
     - Anchor: `Top Right`
     - Position: `X: -20, Y: -20`
     - Width: `120`, Height: `40`
   - Button Text 설정:
     - Text: `경험치 (F)`
     - Font Size: `18`
   - **XP Cost Text 생성**:
     - `BuyXpButton` 하위에 `UI > Text - TextMeshPro` 추가
     - 이름: `XpCostText`
     - Rect Transform:
       - Anchor: `Bottom Center`
       - Position: `X: 0, Y: -25`
       - Width: `120`, Height: `20`
     - Text: `4G`
     - Font Size: `14`
     - Color: `Yellow`

3. **Lock Button 생성**:
   - `ShopPanel` 선택
   - 우클릭 > `UI > Button - TextMeshPro`
   - 이름: `LockButton`
   - Rect Transform 설정:
     - Anchor: `Top Right`
     - Position: `X: -280, Y: -20`
     - Width: `120`, Height: `40`
   - Button Text 설정:
     - Text: `잠금`
     - Font Size: `18`
   - **Lock Text 생성**:
     - `LockButton`의 TextMeshProUGUI를 사용하거나 별도 Text 생성
     - 이름: `LockText` (Button의 Text 컴포넌트 사용)
     - Text: `Lock`
     - Font Size: `18`

4. **ShopUI에 버튼 할당**:
   - `ShopPanel` 선택
   - Inspector의 `ShopUI` 컴포넌트에서:
     - Reroll Button: `RerollButton` 드래그
     - Buy Xp Button: `BuyXpButton` 드래그
     - Lock Button: `LockButton` 드래그
     - Reroll Cost Text: `RerollCostText` 드래그
     - Xp Cost Text: `XpCostText` 드래그
     - Lock Text: `LockButton`의 TextMeshProUGUI 드래그

#### 5.9.4 ShopUI 최종 확인

1. **컴포넌트 확인**:
   - `ShopPanel` 선택
   - Inspector에서 `ShopUI` 컴포넌트 확인
   - 모든 필드가 올바르게 할당되었는지 확인
   - Settings 섹션:
     - Reroll Cost: `2`
     - Xp Cost: `4`

---

### 5.10 대기석 시스템 설정 (3D 월드 좌표계)

대기석은 Canvas UI가 아닌 **3D 월드 좌표계**에 구현됩니다. 필드 타일과 동일한 방식으로 생성되며, 필드 하단에 위치합니다.

#### 5.10.1 BenchSlotPrefab 생성

1. **3D 오브젝트 생성**:
   - Hierarchy에서 우클릭 > `3D Object > Cylinder` 선택
   - 이름: `BenchSlotBase`
   - Transform 설정:
     - Position: `(0, 0, 0)`
     - Rotation: `(0, 0, 0)`
     - Scale: `X: 1, Y: 0.1, Z: 1` (얇은 원판 형태)
   - **참고**: TilePrefab과 동일한 방식으로 생성합니다. 육각형 모델이 있다면 사용 가능합니다.

2. **Collider 추가**:
   - `BenchSlotBase` 선택
   - Inspector에서 `Mesh Collider` 또는 `Box Collider` 확인
   - 없으면 `Add Component > Physics > Mesh Collider` 추가
   - Mesh Collider 설정:
     - Mesh: `BenchSlotBase`의 메시 자동 할당
     - Convex: `체크 해제` (정적 오브젝트이므로)

3. **Material 및 색상 설정**:
   - TilePrefab과 구분되도록 다른 Material 사용 권장
   - `Assets/_Project/Art/Materials/` 폴더에서 Material 생성
   - 이름: `BenchSlotMaterial`
   - Material 설정:
     - Albedo 색상: `어두운 회색` (예: `RGB: 80, 80, 80`) - 필드 타일과 구분
     - Shader: `Universal Render Pipeline/Lit`
     - Metallic: `0`
     - Smoothness: `0.2`
   - Material 적용:
     - `BenchSlotBase`의 Mesh Renderer에 `BenchSlotMaterial` 할당

4. **Layer 설정**:
   - `BenchSlotBase` 선택
   - Inspector 상단 `Layer` 드롭다운에서 `Tile` 레이어 선택
   - (TilePrefab과 동일한 레이어 사용)

5. **BenchSlot 컴포넌트 추가**:
   - `BenchSlotBase` 선택
   - Inspector에서 `Add Component > BenchSlot` 추가
   - BenchSlot 컴포넌트 설정:
     - Default Color: `회색` (예: `RGB: 100, 100, 100`)
     - Highlight Color: `노란색` (예: `RGB: 255, 255, 0`)

6. **프리팹으로 저장**:
   - `BenchSlotBase`를 `Assets/_Project/Prefabs/BenchSlotPrefab`으로 드래그
   - 프리팹이 생성되면 Hierarchy의 원본은 삭제해도 됩니다

#### 5.10.2 FieldManager에 대기석 설정 추가

1. **BenchOrigin 설정 (선택사항)**:
   - `FieldManager` GameObject 선택
   - Inspector의 `FieldManager` 컴포넌트에서 `Bench Settings` 섹션 확인
   - **옵션 A**: BenchOrigin Transform 사용
     - Hierarchy에서 우클릭 > `Create Empty`
     - 이름: `BenchOrigin`
     - Transform 설정:
       - Position: `X: 0, Y: 0, Z: -5` (필드 하단, Z축 음의 방향)
       - 또는 필드 중앙 하단에 수동 배치
     - `FieldManager`의 `Bench Origin` 필드에 `BenchOrigin` 드래그 앤 드롭
   - **옵션 B**: BenchOrigin 비워두기 (자동 계산)
     - `Bench Origin` 필드를 비워두면 필드 하단 중앙에 자동 배치됩니다

2. **BenchSlotPrefab 할당**:
   - `FieldManager` Inspector의 `Bench Settings` 섹션
   - `Bench Slot Prefab` 필드에 `Assets/_Project/Prefabs/BenchSlotPrefab` 드래그 앤 드롭

3. **Bench Slot Spacing 설정**:
   - `Bench Slot Spacing`: `1.5` (슬롯 간 간격, 필요시 조정)
   - 슬롯이 겹치거나 너무 멀리 떨어져 있으면 이 값을 조정

4. **Bench Container 생성 (선택사항)**:
   - Hierarchy에서 우클릭 > `Create Empty`
   - 이름: `BenchContainer`
   - `FieldManager`의 자식으로 만들기 (드래그 앤 드롭)
   - Transform 설정:
     - Position: `(0, 0, 0)`
   - `FieldManager` Inspector의 `Bench Container` 필드에 `BenchContainer` 드래그 앤 드롭
   - **참고**: 비워두면 `FieldManager`의 자식으로 생성됩니다

#### 5.10.3 대기석 생성 확인

1. **Play 모드 테스트**:
   - Play 버튼 클릭
   - `FieldManager.Start()` 실행 시 `GenerateBench()` 자동 호출
   - Scene 뷰에서 필드 하단에 9개의 대기석 슬롯이 생성되는지 확인
   - 슬롯 이름: `BenchSlot_0` ~ `BenchSlot_8`

2. **위치 확인**:
   - Game 뷰 또는 Scene 뷰에서 대기석이 필드 하단에 일직선으로 배치되었는지 확인
   - 중앙 정렬되어 있는지 확인

3. **레이캐스트 확인**:
   - Play 모드에서 마우스로 대기석 슬롯을 클릭할 수 있는지 확인
   - `DragDropManager`가 대기석을 감지하는지 확인

#### 5.10.4 대기석 유닛 시각화 확인

1. **유닛 구매 테스트**:
   - 상점에서 유닛 구매
   - 대기석에 3D 유닛이 표시되는지 확인
   - `FieldManager.UpdateBenchVisuals()`가 자동으로 호출되는지 확인

2. **드래그 앤 드롭 테스트**:
   - 대기석 유닛을 클릭하고 드래그
   - 필드 타일 위에 드롭 → 배치 확인
   - 필드 유닛을 클릭하고 대기석 슬롯 위에 드롭 → 복귀 확인
   - 대기석 내에서 슬롯 간 이동 → Swap 확인

#### 5.10.5 기존 Canvas UI 제거 (중요)

**주의**: 이전에 Canvas 기반 `BenchPanel`을 생성했다면 제거해야 합니다.

1. **BenchPanel 제거**:
   - Hierarchy에서 `Canvas` 하위의 `BenchPanel` GameObject 찾기
   - `BenchPanel` 선택 후 `Delete` 키 누르기
   - 또는 우클릭 > `Delete`

2. **관련 프리팹 제거 (선택사항)**:
   - `Assets/_Project/Prefabs/` 폴더에서 UI 기반 `BenchSlotPrefab`이 있다면 삭제
   - (3D `BenchSlotPrefab`과 혼동 주의)

---

### 5.11 SellZoneUI 설정

#### 5.11.1 SellZonePanel 생성

1. **Panel 생성**:
   - Hierarchy에서 `Canvas` 선택
   - 우클릭 > `UI > Panel`
   - 이름: `SellZonePanel`

2. **Panel 위치 및 크기 설정**:
   - Rect Transform 설정:
     - Anchor: `Bottom Left` (하단 좌측)
     - Position: `X: 100, Y: 100` (좌측에서 100픽셀, 하단에서 100픽셀 위)
     - Width: `150`
     - Height: `150`
   - Image 컴포넌트:
     - Color: `빨간색 반투명` (예: `RGBA: 255, 0, 0, 150`)
     - Image Type: `Simple`

3. **SellZoneUI 컴포넌트 추가**:
   - `SellZonePanel` 선택
   - Inspector에서 `Add Component > SellZoneUI` 추가

#### 5.11.2 Visual Feedback 생성

1. **Visual Feedback GameObject 생성**:
   - `SellZonePanel` 선택
   - 우클릭 > `UI > Image`
   - 이름: `VisualFeedback`
   - Rect Transform 설정:
     - Anchor: `Stretch Stretch`
     - Left, Right, Top, Bottom: 모두 `0`
   - Image 컴포넌트:
     - Color: `빨간색` (예: `RGB: 255, 0, 0`)
     - Image Type: `Simple`
   - 기본적으로 비활성화 (체크 해제)

2. **Visual Feedback 텍스트 추가** (선택사항):
   - `VisualFeedback` 하위에 `UI > Text - TextMeshPro` 생성
   - 이름: `SellText`
   - Rect Transform:
     - Anchor: `Center`
     - Position: `X: 0, Y: 0`
     - Width: `150`, Height: `50`
   - Text 설정:
     - Text: `판매`
     - Font Size: `24`
     - Alignment: `Center`
     - Color: `White`
     - Font Style: `Bold`

3. **SellZoneUI에 할당**:
   - `SellZonePanel` 선택
   - Inspector의 `SellZoneUI` 컴포넌트에서:
     - Visual Feedback: `VisualFeedback` 드래그 앤 드롭

#### 5.11.3 SellZoneUI 최종 확인

1. **컴포넌트 확인**:
   - `SellZonePanel` 선택
   - Inspector에서 `SellZoneUI` 컴포넌트 확인
   - Visual Feedback 필드가 할당되었는지 확인

2. **동작 확인**:
   - Play 모드에서 유닛을 드래그하면 `VisualFeedback`이 활성화되어야 함
   - 드롭하면 비활성화되어야 함

---

## 6. 입력 시스템 (Input) 설정

### 6.1 DragDropManager 생성

1. **GameObject 생성**:
   - Hierarchy에서 우클릭 > `Create Empty`
   - 이름: `DragDropManager`
   - Position: `(0, 0, 0)` (위치는 중요하지 않음)

2. **스크립트 추가**:
   - `DragDropManager` 선택
   - Inspector에서 `Add Component > DragDropManager` 추가

### 6.2 Layer 설정

1. **Tile Layer 확인**:
   - 이전 단계([2.4 Layer 설정](#24-layer-설정))에서 생성한 `Tile` 레이어 확인
   - Unity 상단 메뉴 `Edit > Project Settings > Tags and Layers`에서 확인

2. **DragDropManager에 Layer 할당**:
   - `DragDropManager` 선택
   - Inspector의 `DragDropManager` 컴포넌트에서:
     - `Tile Layer` 필드 클릭
     - LayerMask 창에서 `Tile` 레이어 체크
     - 또는 코드에서 `LayerMask.GetMask("Tile")` 사용 시 자동으로 설정됨

### 6.3 References 할당

1. **Sell Zone 할당**:
   - `DragDropManager` 선택
   - Inspector의 `DragDropManager` 컴포넌트에서:
     - `Sell Zone` 필드에 Hierarchy의 `SellZonePanel` 드래그 앤 드롭
     - 또는 `SellZonePanel`을 선택한 후 원형 버튼 클릭하여 할당

### 6.4 Drag Visual Prefab 설정 (선택사항)

1. **Ghost Visual 프리팹 생성**:
   - 드래그 중 마우스를 따라다닐 3D 오브젝트 생성
   - Hierarchy에서 우클릭 > `3D Object > Sphere` 선택
   - 이름: `DragGhost`
   - Transform 설정:
     - Scale: `(0.5, 0.5, 0.5)` (작은 크기)
   - Material 설정:
     - 반투명 Material 생성 (예: `RGBA: 255, 255, 255, 150`)
     - 또는 노란색 반투명 (예: `RGBA: 255, 255, 0, 150`)
   - Collider 제거:
     - `Sphere Collider` 컴포넌트 삭제 (레이캐스트 방해 방지)

2. **프리팹으로 저장**:
   - `DragGhost`를 `Assets/_Project/Prefabs/DragGhostPrefab`으로 드래그
   - Hierarchy에서 원본 삭제

3. **DragDropManager에 할당**:
   - `DragDropManager` 선택
   - Inspector의 `DragDropManager` 컴포넌트에서:
     - `Drag Visual Prefab` 필드에 `DragGhostPrefab` 드래그 앤 드롭
   - **참고**: 이 필드를 비워두면 기본 Sphere가 자동 생성됩니다

### 6.5 DragDropManager 최종 확인

1. **컴포넌트 확인**:
   - `DragDropManager` 선택
   - Inspector에서 `DragDropManager` 컴포넌트 확인:
     - Tile Layer: `Tile` 레이어가 선택되었는지 확인
     - Sell Zone: `SellZonePanel`이 할당되었는지 확인
     - Drag Visual Prefab: (선택사항) `DragGhostPrefab`이 할당되었는지 확인

2. **동작 테스트**:
   - Play 모드에서:
     - 대기석의 유닛을 클릭하고 드래그 → Ghost Visual이 마우스를 따라다니는지 확인
     - 필드 타일 위에 드롭 → 유닛이 배치되는지 확인
     - SellZone 위에 드롭 → 유닛이 판매되는지 확인

---

## 7. Resources 폴더 및 데이터 파일 설정

### 7.1 Resources 폴더 생성

1. **폴더 생성**:
   - Project 창에서 `Assets` 폴더 선택
   - 우클릭 > `Create > Folder`
   - 이름: `Resources`
   - **중요**: 폴더 이름은 정확히 `Resources`여야 합니다 (대소문자 구분)

### 7.2 LevelData 파일 준비

1. **원본 파일 찾기**:
   - `Common/SuddenEarthDefense.Common/Data/LevelData.json` 파일 위치 확인

2. **Resources로 복사**:
   - 방법 1: 파일 탐색기에서 복사
     - `LevelData.json` 파일을 복사
     - `Assets/Resources/` 폴더에 붙여넣기
     - 이름을 `LevelData.txt`로 변경 (Unity가 TextAsset으로 인식하도록)
   - 방법 2: Unity에서 직접 생성
     - `Assets/Resources/` 폴더 선택
     - 우클릭 > `Create > TextAsset` (없으면 일반 텍스트 파일 생성)
     - 이름: `LevelData`
     - 파일 내용을 `LevelData.json`에서 복사하여 붙여넣기

### 7.3 UnitTable 파일 준비

1. **원본 파일 찾기**:
   - `Common/SuddenEarthDefense.Common/Data/UnitTable.json` 파일 위치 확인
   - 또는 테스트 데이터가 있다면 해당 파일 사용

2. **Resources로 복사**:
   - `LevelData`와 동일한 방법으로 `Assets/Resources/UnitTable.txt` 생성

### 7.4 GameManager에서 파일 로드 확인

1. **GameManager 설정 확인**:
   - `GameManager` 선택
   - Inspector에서 `GameManager` 컴포넌트 확인
   - `Resources.Load<TextAsset>("LevelData")` 코드가 올바른 파일명을 참조하는지 확인

2. **런타임 테스트**:
   - Play 모드 실행
   - Console 창에서 다음 메시지 확인:
     - `"Loaded LevelData"`
     - `"Loaded UnitTable: X entries"` (X는 유닛 개수)
   - 에러가 발생하면 파일 경로와 이름을 다시 확인

---

## 8. 게임 플레이 흐름

### 8.1 시작 시퀀스

1. **게임 시작**:
   - Play 버튼 클릭
   - `GameManager.Awake()` 실행 → 싱글톤 초기화
   - `GameManager.Initialize()` 실행:
     - `UnitDataTable` 및 `LevelDataTable` 로드
     - 모든 Manager 인스턴스 생성
     - 초기 골드 및 레벨 설정

2. **필드 및 대기석 생성**:
   - `FieldManager.Start()` 실행
   - `GenerateGrid()` 호출 → 6x5 그리드 타일 생성
   - 각 타일에 `TileSlot` 컴포넌트 자동 추가
   - `GenerateBench()` 호출 → 9개 대기석 슬롯 생성 (필드 하단)
   - 각 슬롯에 `BenchSlot` 컴포넌트 자동 추가

3. **UI 초기화**:
   - `LevelUI`, `ShopUI` Start 실행
   - 초기 상태 표시

### 8.2 레벨업 테스트

1. **XP 구매**:
   - `F` 키 누르기 또는 `Buy XP` 버튼 클릭
   - `LevelUI.OnBuyXpClicked()` 실행
   - `GameManager.ShopManager.BuyXP()` 호출
   - 골드 차감 및 XP 증가
   - 레벨업 시 `PlayerLevel.AddExperience()`에서 자동 레벨업 처리

### 8.3 상점 및 유닛 배치

1. **유닛 구매**:
   - `ShopUI`에서 유닛 카드 클릭
   - `OnBuyUnitClicked` -> `ShopManager.BuyUnit` 실행
   - 성공 시 골드 차감, 유닛이 `InventoryManager`에 추가됨 (대기석)
   - `FieldManager.UpdateBenchVisuals()`가 자동 호출되어 3D 유닛 표시

2. **드래그 앤 드롭**:
   - `DragDropManager`가 마우스 입력 감지 (3D Physics Raycast)
   - 대기석 유닛 클릭 -> 드래그 -> 필드 타일 위 드롭
   - `BenchManager.TryDeployUnit` 실행 -> 성공 시 필드로 이동
   - `FieldManager`가 3D 유닛 위치 업데이트 (`UnitView`)
   - 필드 유닛 클릭 -> 드래그 -> 대기석 슬롯 위 드롭
   - `BenchManager.TryRecallUnit` 실행 -> 성공 시 대기석으로 복귀

3. **판매**:
   - 유닛 드래그 -> `SellZone` 위 드롭
   - `SellManager.SellUnit` 실행 -> 골드 환급 및 유닛 제거

---

## 9. 문제 해결 (Troubleshooting)

### 9.1 JSON 파일 로드 실패

**증상**: Console에 "Failed to load UnitTable from Resources" 에러

**해결 방법**:
1. `Assets/Resources/` 폴더에 파일이 있는지 확인
2. 파일 이름이 정확한지 확인 (`LevelData`, `UnitTable` - 확장자 제외)
3. 파일이 TextAsset으로 인식되는지 확인 (Inspector에서 확인)
4. `Resources.Load<TextAsset>("파일명")`에서 확장자 없이 이름만 사용

### 9.2 타일이 보이지 않음

**증상**: Play 모드에서 타일이 생성되지 않음

**해결 방법**:
1. `FieldManager`의 `Tile Prefab` 필드가 할당되었는지 확인
2. `Hex Size` 값이 적절한지 확인 (너무 작으면 겹칠 수 있음)
3. 카메라 위치 및 각도 확인
4. `FieldManager.GenerateGrid()` 메서드가 `Start()`에서 호출되는지 확인

### 9.3 DragDropManager가 작동하지 않음

**증상**: 마우스 클릭으로 유닛을 선택할 수 없음

**해결 방법**:
1. `Tile` 레이어가 올바르게 설정되었는지 확인
2. `DragDropManager`의 `Tile Layer` LayerMask에 `Tile` 레이어가 포함되어 있는지 확인
3. 타일 프리팹에 Collider가 있는지 확인
4. UI Raycast가 동작하는지 확인 (BenchSlotUI)

### 9.4 UI가 표시되지 않음

**증상**: UI 요소들이 보이지 않음

**해결 방법**:
1. Canvas가 올바르게 설정되었는지 확인
2. UI 요소들의 Rect Transform 위치 확인
3. Canvas의 Render Mode 확인 (`Screen Space - Overlay` 권장)
4. UI 요소들의 부모-자식 관계 확인

### 9.5 URP 카메라 경고

**증상**: "Camera Main Camera does not contain an additional camera data component" 경고

**해결 방법**:
1. Main Camera 선택
2. Inspector에서 `Add Component` 클릭
3. `Universal Additional Camera Data` 검색 후 추가
4. 기본 설정으로도 충분 (추가 설정 불필요)

### 9.6 ShopUI가 작동하지 않음

**증상**: 상점 카드가 표시되지 않거나 구매 버튼이 작동하지 않음

**해결 방법**:
1. `ShopUI` 컴포넌트의 `Shop Cards` 배열에 5개 카드가 모두 할당되었는지 확인
2. 각 `ShopCardUI`의 `Initialize` 메서드가 호출되는지 확인 (`ShopUI.Start()`에서 호출)
3. `GameManager.Instance`가 null이 아닌지 확인 (초기화 순서 문제)
4. `ShopUI.UpdateUI()` 메서드가 호출되는지 확인
5. Console에서 "Purchase Failed" 메시지 확인 (골드 부족, 대기석 가득 참 등)
6. `ShopManager.ShopSlots`가 올바르게 초기화되었는지 확인

### 9.7 대기석이 생성되지 않거나 유닛이 표시되지 않음

**증상**: 대기석 슬롯이 생성되지 않거나, 유닛이 대기석에 표시되지 않음

**해결 방법**:
1. `FieldManager`의 `Bench Slot Prefab` 필드가 할당되었는지 확인
2. `Bench Slot Spacing` 값이 적절한지 확인 (너무 작으면 겹칠 수 있음)
3. Play 모드에서 `FieldManager.GenerateBench()` 메서드가 `Start()`에서 호출되는지 확인
4. Scene 뷰에서 대기석 슬롯 9개가 필드 하단에 생성되었는지 확인
5. `FieldManager.UpdateBenchVisuals()` 메서드가 호출되는지 확인
   - 유닛 구매 후 자동 호출되어야 함
   - 수동 호출: `FieldManager.UpdateBenchVisuals()`
6. `GameManager.Instance.InventoryManager`가 null이 아닌지 확인
7. `InventoryManager.GetBenchUnit(index)` 메서드가 올바른 유닛을 반환하는지 확인
8. 대기석 슬롯의 Layer가 `Tile`로 설정되었는지 확인 (레이캐스트 감지)
9. 대기석 슬롯에 Collider가 있는지 확인

### 9.8 SellZoneUI가 작동하지 않음

**증상**: 유닛을 드래그해도 SellZone이 활성화되지 않거나 판매가 안 됨

**해결 방법**:
1. `SellZoneUI` 컴포넌트의 `Visual Feedback` 필드가 할당되었는지 확인
2. `DragDropManager`의 `Sell Zone` 필드에 `SellZonePanel`이 할당되었는지 확인
3. `SellZoneUI.IsPointerOver()` 메서드가 올바른 좌표를 받는지 확인
4. `SellZonePanel`의 Rect Transform이 올바른 위치와 크기로 설정되었는지 확인
5. `DragDropManager.OnPointerUp()`에서 `_sellZone.IsPointerOver(mousePos)` 호출이 실행되는지 확인
6. `GameManager.Instance.SellManager`가 null이 아닌지 확인

### 9.9 드래그 앤 드롭이 UI와 3D 간에 충돌함

**증상**: UI 요소를 클릭해도 3D 레이캐스트가 먼저 실행되거나 그 반대

**해결 방법**:
1. `EventSystem`이 Hierarchy에 있는지 확인
2. Canvas의 `Graphic Raycaster` 컴포넌트가 활성화되어 있는지 확인
3. UI 요소들의 `Raycast Target`이 활성화되어 있는지 확인 (필요한 경우만)
4. `DragDropManager.OnPointerDown()`에서 UI Raycast를 먼저 체크하는지 확인 (코드 순서)
5. Canvas의 `Sort Order`가 적절한지 확인 (UI가 3D 위에 렌더링되도록)
6. Camera의 Culling Mask에서 UI Layer가 제외되지 않았는지 확인

### 9.10 ShopCardUI의 버튼이 클릭되지 않음

**증상**: 상점 카드의 구매 버튼을 클릭해도 반응이 없음

**해결 방법**:
1. `ShopCardUI.Initialize()` 메서드가 호출되었는지 확인 (`ShopUI.Start()`에서)
2. `Buy Button` 필드가 올바르게 할당되었는지 확인
3. Button의 `Interactable` 속성이 `true`인지 확인
4. Button이 다른 UI 요소에 가려져 있지 않은지 확인 (Z-order, Parent 순서)
5. `EventSystem`이 활성화되어 있는지 확인
6. Button의 `OnClick` 이벤트에 `ShopCardUI.OnBuyClicked`가 등록되었는지 확인
