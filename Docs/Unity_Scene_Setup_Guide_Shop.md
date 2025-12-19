# 상점 시스템 테스트 Scene 구성 가이드

## 개요

이 문서는 상점 시스템을 테스트하기 위한 Unity Scene 구성 방법을 설명합니다.

## 필수 구성 요소

### 1. Scene 생성

1. Unity Editor에서 `File > New Scene` 선택
2. `Client/Assets/_Project/Scenes/TestShop.unity`로 저장

### 2. 기본 오브젝트 구성

#### 2.1 Canvas 설정

1. Hierarchy에서 `Canvas` 생성 (자동 생성됨)
2. Canvas 설정:
   - Render Mode: `Screen Space - Overlay`
   - Canvas Scaler:
     - UI Scale Mode: `Scale With Screen Size`
     - Reference Resolution: `1920 x 1080`

#### 2.2 EventSystem 확인

- Canvas 생성 시 자동으로 EventSystem이 생성됩니다.
- 없으면 `GameObject > UI > Event System`으로 생성

### 3. Manager 오브젝트 설정

#### 3.1 BenchTestManager

1. Hierarchy에서 빈 GameObject 생성: `BenchTestManager`
2. `BenchTestManager` 컴포넌트 추가
3. Inspector 설정:
   - Test Unit Data Id: `1001` (김병장)
   - Player Id: `1`
   - Max Field Units: `30`
   - Current Gold: `100`

#### 3.2 ShopTestManager

1. Hierarchy에서 빈 GameObject 생성: `ShopTestManager`
2. `ShopTestManager` 컴포넌트 추가
3. Inspector 설정:
   - Bench Test Manager: `BenchTestManager` 오브젝트 드래그
   - Initial Gold: `100`
   - Initial Level: `3`

### 4. 상점 UI 구성

#### 4.1 상점 패널 (하단 중앙)

1. Canvas 하위에 `Panel` 생성: `ShopPanel`
2. RectTransform 설정:
   - Anchor: `Bottom-Center`
   - Width: `1200`
   - Height: `300`
   - Pos Y: `150`

3. `ShopPanel`에 `ShopUI` 컴포넌트 추가

#### 4.2 상점 카드 슬롯 (5개)

1. `ShopPanel` 하위에 `Horizontal Layout Group` 생성: `ShopSlots`
2. Layout Group 설정:
   - Spacing: `10`
   - Child Alignment: `Middle Center`
   - Child Controls Size: `Width`, `Height` 체크
   - Child Force Expand: `Width`, `Height` 체크 해제

3. `ShopSlots` 하위에 카드 슬롯 5개 생성:
   - 각각 `Panel` 생성: `ShopCard0`, `ShopCard1`, ..., `ShopCard4`
   - 각 Panel 설정:
     - Width: `200`
     - Height: `250`
     - Background Image 추가 (Image 컴포넌트)

4. 각 `ShopCard`에 `ShopCardUI` 컴포넌트 추가

5. ShopCardUI Inspector 설정:
   - Background Image: 해당 Panel의 Image 컴포넌트 드래그
   - Unit Name Text: Panel 하위에 TextMeshPro 생성 후 연결
   - Cost Text: Panel 하위에 TextMeshPro 생성 후 연결
   - Buy Button: Panel 전체를 Button으로 만들거나 하위에 Button 생성 후 연결
   - Owned Indicator: Panel 하위에 Image 또는 GameObject 생성 (보유 중 표시용)

#### 4.3 상점 버튼들

1. `ShopPanel` 하위에 버튼들 생성:

   **리롤 버튼:**
   - `Button` 생성: `RerollButton`
   - Text: "새로고침 (D)"
   - `ShopUI`의 Reroll Button 필드에 연결

   **XP 구매 버튼:**
   - `Button` 생성: `BuyXPButton`
   - Text: "경험치 구매 (F)"
   - `ShopUI`의 Buy XP Button 필드에 연결

   **잠금 버튼:**
   - `Button` 생성: `LockButton`
   - Text: "잠금"
   - `ShopUI`의 Lock Button 필드에 연결

2. `ShopPanel` 하위에 텍스트들 생성:

   **골드 표시:**
   - `TextMeshProUGUI` 생성: `GoldText`
   - `ShopUI`의 Gold Text 필드에 연결

   **레벨 표시:**
   - `TextMeshProUGUI` 생성: `LevelText`
   - `ShopUI`의 Level Text 필드에 연결
   - EventTrigger 추가 (툴팁용)

   **리롤 비용:**
   - `TextMeshProUGUI` 생성: `RerollCostText`
   - Text: "2G"
   - `ShopUI`의 Reroll Cost Text 필드에 연결

   **XP 구매 비용:**
   - `TextMeshProUGUI` 생성: `BuyXPCostText`
   - Text: "4G"
   - `ShopUI`의 Buy XP Cost Text 필드에 연결

   **잠금 상태:**
   - `TextMeshProUGUI` 생성: `LockStatusText`
   - `ShopUI`의 Lock Status Text 필드에 연결

#### 4.4 확률 툴팁

1. `ShopPanel` 하위에 `Panel` 생성: `ProbabilityTooltip`
2. 설정:
   - Width: `250`
   - Height: `150`
   - Background Image 추가
   - 기본적으로 비활성화 (SetActive(false))

3. `ProbabilityTooltip` 하위에 `TextMeshProUGUI` 생성: `ProbabilityTooltipText`
4. `ShopUI`의 Probability Tooltip 필드들에 연결

### 5. 레벨 조절 UI (테스트용, 상단 우측)

1. Canvas 하위에 `Panel` 생성: `LevelControlPanel`
2. RectTransform 설정:
   - Anchor: `Top-Right`
   - Width: `300`
   - Height: `200`
   - Pos X: `-150`
   - Pos Y: `-100`

3. `LevelControlPanel`에 `LevelControlUI` 컴포넌트 추가

4. `LevelControlPanel` 하위에 버튼들 생성:
   - `Button`: "Level +" → Level Up Button 연결
   - `Button`: "Level -" → Level Down Button 연결
   - `Button`: "Add Gold (+50)" → Add Gold Button 연결

5. `LevelControlPanel` 하위에 텍스트들 생성:
   - `TextMeshProUGUI`: "Level: 3" → Level Text 연결
   - `TextMeshProUGUI`: "XP: 0/4" → Experience Text 연결
   - `TextMeshProUGUI`: "Gold: 100" → Gold Text 연결

### 6. ShopUI 컴포넌트 연결

`ShopUI` Inspector에서 다음 필드들을 연결:

- Shop Test Manager: `ShopTestManager` 오브젝트
- Shop Cards: `ShopCard0` ~ `ShopCard4` 배열 (5개)
- Reroll Button: `RerollButton`
- Buy XP Button: `BuyXPButton`
- Lock Button: `LockButton`
- Gold Text: `GoldText`
- Level Text: `LevelText`
- Reroll Cost Text: `RerollCostText`
- Buy XP Cost Text: `BuyXPCostText`
- Lock Status Text: `LockStatusText`
- Probability Tooltip: `ProbabilityTooltip`
- Probability Tooltip Text: `ProbabilityTooltipText`

### 7. ShopCardUI 컴포넌트 연결

각 `ShopCard`의 `ShopCardUI` Inspector에서:

- Background Image: 해당 Panel의 Image 컴포넌트
- Unit Name Text: Panel 하위 TextMeshPro
- Cost Text: Panel 하위 TextMeshPro
- Buy Button: Panel 또는 하위 Button
- Owned Indicator: 보유 중 표시용 GameObject

### 8. 기존 시스템 연동

#### 8.1 대기석 UI

- 기존 `BenchTest` Scene의 대기석 UI를 복사하거나
- `BenchUI` 컴포넌트를 Scene에 추가

#### 8.2 필드 그리드 UI

- 기존 `BenchTest` Scene의 필드 그리드 UI를 복사하거나
- `FieldGridUI` 컴포넌트를 Scene에 추가

#### 8.3 UnitVisualizer

- 기존 `BenchTest` Scene의 `UnitVisualizer`를 복사하거나
- 새로 생성하여 유닛 시각화 설정

### 9. 테스트 데이터 설정

#### 9.1 유닛 데이터 확장

`BenchTestManager`의 `LoadTestUnitData` 메서드를 수정하여 더 많은 유닛 추가:

```csharp
var testUnits = new List<UnitData>
{
    // 1코스트
    new UnitData { Id = 1001, Name = "김병장", Cost = 1, ... },
    new UnitData { Id = 1002, Name = "유닛2", Cost = 1, ... },
    // ... 더 많은 유닛들
    
    // 2코스트
    new UnitData { Id = 2001, Name = "유닛3", Cost = 2, ... },
    // ...
};
```

### 10. 최종 확인 사항

- [ ] ShopTestManager가 BenchTestManager를 참조
- [ ] ShopUI가 ShopTestManager를 참조
- [ ] ShopCardUI 5개가 모두 ShopUI를 참조
- [ ] 모든 버튼이 연결됨
- [ ] 모든 텍스트가 연결됨
- [ ] 확률 툴팁이 설정됨
- [ ] 레벨 조절 UI가 작동함
- [ ] 대기석 UI와 연동됨
- [ ] UnitVisualizer가 작동함

## 테스트 시나리오

1. **리롤 테스트:**
   - 리롤 버튼 클릭 또는 D키
   - 골드 2G 차감 확인
   - 상점 슬롯 5개가 새로고침되는지 확인

2. **구매 테스트:**
   - 상점 카드 클릭
   - 골드 차감 확인
   - 대기석에 유닛 배치 확인
   - 자동 합성 확인

3. **XP 구매 테스트:**
   - XP 구매 버튼 클릭 또는 F키
   - 골드 4G 차감 확인
   - 경험치 +4 확인
   - 레벨업 시 확률 테이블 변경 확인

4. **잠금 테스트:**
   - 잠금 버튼 클릭
   - 잠금 후 리롤해도 슬롯 유지 확인

5. **레벨 조절 테스트:**
   - 레벨 증가/감소 버튼
   - 레벨 변경 시 확률 테이블 변경 확인

6. **풀 시스템 테스트:**
   - 동일 유닛 여러 번 구매
   - 풀 고갈 시 해당 유닛이 더 이상 나오지 않는지 확인

## 문제 해결

### 상점이 표시되지 않음
- ShopTestManager가 BenchTestManager를 참조하는지 확인
- ShopUI가 ShopTestManager를 참조하는지 확인

### 카드가 표시되지 않음
- ShopCardUI가 ShopUI를 참조하는지 확인
- ShopUI의 Shop Cards 배열이 모두 연결되었는지 확인

### 버튼이 작동하지 않음
- EventSystem이 Scene에 있는지 확인
- 버튼이 ShopUI에 연결되었는지 확인

### 확률 툴팁이 표시되지 않음
- LevelText에 EventTrigger가 추가되었는지 확인
- ProbabilityTooltip이 ShopUI에 연결되었는지 확인

