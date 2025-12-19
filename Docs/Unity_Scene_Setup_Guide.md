# Unity Scene 구성 가이드 - 대기석 시스템 테스트

## 개요

이 가이드는 `TestBenchSystem.unity` Scene을 구성하여 대기석 시스템과 유닛 합성 시스템을 테스트할 수 있도록 안내합니다.

## 사전 준비

### 1. Common DLL 빌드 및 복사

1. Visual Studio 2022에서 `SuddenEarthDefense.Common` 프로젝트 빌드
2. 빌드된 DLL 파일들을 Unity로 복사:
   ```
   Common/SuddenEarthDefense.Common/bin/Release/netstandard2.1/
   ├── SuddenEarthDefense.Common.dll
   ├── SuddenEarthDefense.Common.pdb
   └── System.Text.Json.dll (또는 Newtonsoft.Json.dll)
   ```
   → `Client/Assets/Plugins/Shared.Logic/` 폴더로 복사

3. Unity Editor 재시작 (DLL 로드)

## Scene 구성

### 1. 새 Scene 생성

1. Unity Editor에서 `Assets/_Project/Scenes/` 폴더 우클릭
2. Create → Scene
3. 이름: `TestBenchSystem`
4. Scene 저장

### 2. 기본 씬 설정

#### 2.1 Camera 설정
- Main Camera 선택
- Position: (0, 10, -10)
- Rotation: (45, 0, 0)
- Projection: Perspective

#### 2.2 Lighting 설정
- Hierarchy → Create → Light → Directional Light
- Rotation: (50, -30, 0)

### 3. Canvas 구성

#### 3.1 Canvas 생성
1. Hierarchy → 우클릭 → UI → Canvas
2. Canvas 설정:
   - Render Mode: Screen Space - Overlay
   - Canvas Scaler → UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920 x 1080

#### 3.2 EventSystem 확인
- Canvas 생성 시 자동으로 EventSystem이 생성됨
- 없으면: Hierarchy → 우클릭 → UI → Event System

### 4. UI 패널 구성

#### 4.1 대기석 패널 (하단)

```
Canvas
└── BenchPanel (Panel)
    ├── Layout Group (Horizontal Layout Group)
    │   ├── Spacing: 10
    │   └── Child Alignment: Middle Center
    └── BenchSlots (9개 자동 생성됨 - BenchUI 스크립트에서)
```

**설정:**
1. Canvas 하위에 Panel 생성: 이름 `BenchPanel`
2. RectTransform 설정:
   - Anchor: Bottom-Stretch
   - Pos Y: 50
   - Height: 100
   - Left/Right: 50
3. `BenchUI` 컴포넌트 추가
4. Inspector에서:
   - Test Manager: TestManager GameObject 드래그
   - Slots Parent: BenchPanel 자신 드래그

#### 4.2 필드 그리드 패널 (중앙)

```
Canvas
└── FieldPanel (Panel)
    └── GridLayoutGroup (자동 생성됨 - FieldGridUI 스크립트에서)
        └── GridCells (30개 자동 생성됨)
```

**설정:**
1. Canvas 하위에 Panel 생성: 이름 `FieldPanel`
2. RectTransform 설정:
   - Anchor: Center
   - Width: 600
   - Height: 500
   - Pos Y: 0
3. `FieldGridUI` 컴포넌트 추가
4. Inspector에서:
   - Test Manager: TestManager GameObject 드래그
   - Grid Parent: FieldPanel 자신 드래그
   - Grid Width: 6
   - Grid Height: 5

#### 4.3 상점 패널 (상단)

```
Canvas
└── ShopPanel (Panel)
    ├── BuyButton1 (Button) - "Buy Unit (1 Gold)"
    ├── BuyButton3 (Button) - "Buy 3 Units (3 Gold)"
    └── BuyButton9 (Button) - "Buy 9 Units (9 Gold)"
```

**설정:**
1. Canvas 하위에 Panel 생성: 이름 `ShopPanel`
2. RectTransform 설정:
   - Anchor: Top-Stretch
   - Pos Y: -50
   - Height: 100
3. 버튼 3개 생성:
   - 각 버튼에 Text 컴포넌트 추가
   - 버튼 이름 표시

#### 4.4 판매 영역 (우측 하단)

```
Canvas
└── SellZone (Panel)
    └── PriceText (TextMeshProUGUI)
```

**설정:**
1. Canvas 하위에 Panel 생성: 이름 `SellZone`
2. RectTransform 설정:
   - Anchor: Bottom-Right
   - Pos X: -100
   - Pos Y: 50
   - Width: 150
   - Height: 100
3. `SellZoneUI` 컴포넌트 추가
4. Inspector에서:
   - Test Manager: TestManager GameObject 드래그
   - Background Image: SellZone Panel의 Image 드래그
5. TextMeshProUGUI 추가:
   - 이름: `PriceText`
   - Text: "Sell Zone"
   - Alignment: Center

### 5. 매니저 GameObject 구성

#### 5.1 TestManager
1. Hierarchy → Create Empty: 이름 `TestManager`
2. `BenchTestManager` 컴포넌트 추가
3. Inspector 설정:
   - Test Unit Data Id: 1001
   - Player Id: 1
   - Max Field Units: 30
   - Current Gold: 100

#### 5.2 VisualizerManager
1. Hierarchy → Create Empty: 이름 `VisualizerManager`
2. `UnitVisualizer` 컴포넌트 추가
3. Inspector 설정:
   - Grid Cell Size: 1.0
   - Field Offset: (0, 0, 0)
   - Bench Offset: (0, 0, -5)

### 6. 버튼 이벤트 연결

#### 6.1 상점 버튼 연결
각 Buy 버튼의 OnClick 이벤트에 다음 연결:

**BuyButton1:**
```csharp
// BenchTestManager의 TryPurchaseUnit 호출
// Inspector에서:
// - TestManager 드래그
// - BenchTestManager.TryPurchaseUnit(1001, 1) 선택
```

**BuyButton3:**
```csharp
// 3번 반복 호출 또는 별도 메서드 생성
```

**BuyButton9:**
```csharp
// 9번 반복 호출 또는 별도 메서드 생성
```

**간단한 방법:**
`BenchTestManager`에 다음 메서드 추가 후 버튼에 연결:
```csharp
public void BuySingleUnit()
{
    TryPurchaseUnit(1001, 1);
}

public void BuyThreeUnits()
{
    for (int i = 0; i < 3; i++)
    {
        TryPurchaseUnit(1001, 1);
    }
}

public void BuyNineUnits()
{
    for (int i = 0; i < 9; i++)
    {
        TryPurchaseUnit(1001, 1);
    }
}
```

## 테스트 시나리오

### 시나리오 1: 기본 구매 및 대기석 배치
1. "Buy Unit" 버튼 클릭
2. 확인:
   - 대기석 0번 슬롯에 유닛 배치
   - 골드 차감 (100 → 99)
   - Console에 로그 출력

### 시나리오 2: 대기석 가득 참
1. "Buy 9 Units" 버튼 클릭 (대기석 9개 채우기)
2. 다시 "Buy Unit" 버튼 클릭
3. 확인:
   - "Bench is full" 메시지 출력
   - 구매 실패

### 시나리오 3: 합성 가능한 경우 구매 허용
1. 대기석에 1성 유닛 2개 배치
2. "Buy Unit" 버튼 클릭
3. 확인:
   - 대기석이 가득 찬 상태에서도 구매 성공
   - 자동 합성 발생 (2성 유닛 생성)

### 시나리오 4: 대기석 내 이동 (Drag & Drop)
1. 대기석에 유닛 2개 배치
2. 유닛을 드래그하여 다른 슬롯으로 이동
3. 확인:
   - 유닛 위치 변경
   - 합성 가능하면 자동 합성

### 시나리오 5: 대기석 → 필드 출전
1. 대기석에 유닛 배치
2. 유닛을 드래그하여 필드 그리드로 이동
3. 확인:
   - 필드에 유닛 배치
   - 대기석 슬롯 비워짐

### 시나리오 6: 필드 → 대기석 복귀
1. 필드에 유닛 배치
2. 유닛을 드래그하여 대기석으로 이동
3. 확인:
   - 대기석에 유닛 배치
   - 필드 그리드 비워짐

### 시나리오 7: 유닛 판매
1. 대기석에 유닛 배치
2. 유닛을 드래그하여 판매 영역(SellZone)으로 이동
3. 확인:
   - 유닛 제거
   - 골드 환급
   - 골드 UI 업데이트

### 시나리오 8: 합성 시스템 연동
1. "Buy 3 Units" 버튼 클릭
2. 확인:
   - 3개 유닛 구매
   - 자동 합성 발생
   - 2성 유닛 1개 생성
   - 제거된 유닛 시각화 제거

## 문제 해결

### DLL 로드 오류
- **증상**: `TypeLoadException` 또는 `FileNotFoundException`
- **해결**: 
  1. DLL이 `Assets/Plugins/Shared.Logic/`에 있는지 확인
  2. Unity 재시작
  3. Assets → Reimport All

### BenchIndex 에러
- **증상**: `'UnitInstance' does not contain a definition for 'BenchIndex'`
- **해결**:
  1. Common 프로젝트 재빌드
  2. DLL을 Unity에 다시 복사
  3. Unity 재시작

### Drag & Drop이 작동하지 않음
- **증상**: 유닛을 드래그해도 반응 없음
- **해결**:
  1. EventSystem이 있는지 확인
  2. Canvas의 GraphicRaycaster 확인
  3. UI 요소에 Image 컴포넌트가 있는지 확인 (Raycast Target 체크)

### 합성이 자동으로 발생하지 않음
- **증상**: 3개 유닛을 구매해도 합성 안됨
- **해결**:
  1. Console 로그 확인
  2. `MergeManager.TryMerge()` 호출 확인
  3. `OnUnitUpgrade` 이벤트 구독 확인

## 추가 개선 사항

### UI 개선
- 유닛 프리팹 생성 및 사용
- 별 아이콘 이미지 추가
- 골드 UI 표시
- 인벤토리 상태 UI 개선

### 애니메이션
- Swap 시 Lerp 애니메이션
- 합성 이펙트 파티클
- 판매 시 페이드 아웃

### 사운드
- 구매 사운드
- 합성 사운드
- 판매 사운드

## 체크리스트

- [ ] Common DLL 빌드 및 복사 완료
- [ ] TestBenchSystem Scene 생성 완료
- [ ] Canvas 및 UI 패널 구성 완료
- [ ] TestManager 및 VisualizerManager 설정 완료
- [ ] 버튼 이벤트 연결 완료
- [ ] Play 모드에서 기본 구매 테스트 성공
- [ ] 대기석 가득 참 테스트 성공
- [ ] 합성 시스템 연동 테스트 성공
- [ ] Drag & Drop 테스트 성공
- [ ] 판매 테스트 성공

이 가이드를 따라 Scene을 구성하면 대기석 시스템과 유닛 합성 시스템을 완전히 테스트할 수 있습니다.

