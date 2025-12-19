# [UI] 정보 패널 및 상호작용 시스템 (Inspector UI & Interaction)

## 1. 개요 (Overview)

본 문서는 필드 위의 유닛(Unit) 또는 몬스터(Monster)를 선택했을 때, 화면 우측에 나타나는 **상세 정보 패널**의 디자인 및 기능을 정의한다.
TFT와 유사하게 **직관적인 아이콘 기반의 스탯 표시**와 **유닛/몬스터별 차별화된 레이아웃**을 제공한다.

---

## 2. 레이아웃 및 디자인 (Layout & Design)

### 2.1 공통 패널 구조 (Common Container)

* **위치:** 화면 **우측** (Canvas Right Anchor).
* **크기:** 너비 350px ~ 400px (FHD 기준), 높이는 내용에 따라 가변(Vertical Layout).
* **애니메이션:**
* **Open:** 우측에서 좌측으로 슬라이드 인 (EaseOut, 0.2s).
* **Close:** 빈 공간 클릭 시 우측으로 슬라이드 아웃.


* **배경:** 짙은 남색/검정색 반투명 (Alpha 80%), 블러(Blur) 처리 권장.

---

## 3. 상세 구성 (Panel Variants)

선택한 대상의 태그(Tag)에 따라 패널의 내용이 교체된다.

### 3.1 유닛 정보 패널 (Unit Inspector)

플레이어의 기물을 클릭했을 때 표시된다.

1. **헤더 (Header):**
* **초상화 (Portrait):** 좌측 상단 원형/사각형 이미지.
* **이름 (Name):** 유닛 이름 (예: "해변의 궁수").
* **등급 (Stars):** ★★★ (1~3성 표시, 황금색).
* **직업/속성:** 텍스트 또는 아이콘 (예: "물리 / 원거리").


2. **스탯 그리드 (Stat Grid):** 2열 구조로 배치.
* ⚔️ **공격력 (AD):** 수치 (증가 시 녹색 표기).
* ✨ **주문력 (AP):** 수치 (%).
* 🏹 **공격 속도 (AS):** 수치 (0.7 등).
* 🎯 **사거리 (Range):** 수치 (격자 수).
* 💧 **마나 (Mana):** 현재/최대 (Bar 형태 + 텍스트 "0/60").
* 💥 **치명타 (Crit):** 확률 (%) / 배율 (%).


3. **스킬 정보 (Active Skill):**
* **아이콘:** 스킬 이미지.
* **이름 & 설명:** "화살비: 범위 내 적에게 AD의 200% 피해를 입힙니다."


4. **하단 버튼 (Footer):**
* **판매 버튼 (Sell):** "판매: +3 Gold" (전투 중에는 비활성화).



### 3.2 몬스터 정보 패널 (Monster Inspector)

웨이브 몬스터를 클릭했을 때 표시된다. (붉은색 테마 권장)

1. **헤더 (Header):**
* **초상화:** 몬스터 얼굴.
* **이름:** (예: "아이언 골렘").
* **타입:** "일반" / "보스 (BOSS)". (보스는 붉은 해골 아이콘 강조)


2. **스탯 그리드 (Stat Grid):**
* ❤️ **체력 (HP):** 현재 / 최대 (실시간 갱신).
* 🛡️ **방어력 (DEF):** 수치 (물리 피해 감소율 % 병기).
* 🔮 **마법저항 (MR):** 수치 (마법 피해 감소율 % 병기).
* 🦶 **이동속도 (MS):** 수치.
* 🛡️ **강인함 (Tenacity):** CC 저항률 %.


3. **특성 정보 (Traits):**
* 보스나 특수 몬스터의 경우 패시브 설명 (예: "체력이 50% 이하일 때 광폭화").



---

## 4. 상호작용 로직 (Interaction Logic)

**"드래그(배치)"**와 **"클릭(정보 보기)"**을 구분하는 핵심 알고리즘이다. 유니티 `IPointerDownHandler`, `IPointerUpHandler`, `IDragHandler`를 사용한다.

### 4.1 판정 알고리즘

1. **Pointer Down (터치 시작):**
* `isDragging = false`
* `touchStartTime = Time.time`
* `startPosition = Input.mousePosition`


2. **On Drag (드래그 중):**
* 이동 거리가 **Threshold (예: 10px)** 이상일 경우:
* `isDragging = true`
* 유닛 들기(Lift) 및 이동 로직 실행.
* **정보 패널 닫기 (Hide Panel).**




3. **Pointer Up (터치 종료):**
* 만약 `isDragging == false` 라면? (즉, 제자리에서 눌렀다 뗐다면)
* **-> 이것은 "클릭"이다.**
* **-> 정보 패널 열기 (Show Panel).**


* 만약 `isDragging == true` 라면?
* 유닛 배치(Drop) 로직 실행.





### 4.2 예외 처리

* **빈 땅 클릭:** 정보 패널 닫기.
* **전투 중 클릭:** 유닛 이동(드래그)은 막히지만, 정보 패널(클릭)은 열려야 함.

---

## 5. 유니티 구현 가이드 (Implementation)

### 5.1 계층 구조 (Hierarchy)

```text
Canvas (Screen Space - Overlay)
 ├── GameView (In-game World)
 └── UI_Overlay
     ├── ... (Other UIs)
     └── InspectorPanel (Panel) - [Anchor: Right Stretch]
         ├── Background (Image, Black, Alpha 0.8)
         ├── Content_Unit (GameObject)
         │   ├── Header_Area
         │   │   ├── Text_Name (TMP)
         │   │   ├── Stars_Layout (Horizontal Group)
         │   ├── Stats_Grid (GridLayoutGroup)
         │   │   ├── Stat_Slot_AD (Icon + Text)
         │   │   ├── Stat_Slot_AP
         │   │   └── ...
         │   └── Skill_Area
         └── Content_Monster (GameObject)
             ├── ... (Monster Layout)

```

### 5.2 스크립트 설계 (InspectorUI.cs)

싱글톤 또는 UI 매니저가 관리하며, 이벤트를 받아 갱신한다.

```csharp
public class InspectorUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject unitPanelRoot;
    public GameObject monsterPanelRoot;

    [Header("Unit Components")]
    public TextMeshProUGUI unitNameText;
    public TextMeshProUGUI unitADText;
    // ... 기타 UI 바인딩

    private Unit _currentUnit; // 실시간 갱신을 위해 참조 유지

    public void ShowUnitInfo(Unit unit)
    {
        _currentUnit = unit;
        monsterPanelRoot.SetActive(false);
        unitPanelRoot.SetActive(true);
        
        // 애니메이션 재생 (Slide In)
        // 데이터 바인딩 (이름, 스탯 등 Text 갱신)
        UpdateDynamicStats(); 
    }

    public void ShowMonsterInfo(Monster monster)
    {
        _currentUnit = null;
        unitPanelRoot.SetActive(false);
        monsterPanelRoot.SetActive(true);
        
        // 데이터 바인딩
    }

    public void Hide()
    {
        _currentUnit = null;
        // 애니메이션 재생 (Slide Out)
    }

    private void Update()
    {
        // 선택된 유닛이 있다면 실시간 변동 수치(MP, HP) 갱신
        if (_currentUnit != null)
        {
            manaBar.fillAmount = _currentUnit.CurrentMP / _currentUnit.Stat.MaxMP;
        }
    }
}

```

### 📝 개발 체크리스트

1. **Prefab:** `InspectorPanel` 프리팹 제작 (Unit용/Monster용 하위 오브젝트 분리).
2. **Input:** `DragDropManager.cs`에서 `PointerUp` 시 `isDragging` 여부에 따라 `InspectorUI.Show()` 호출 분기 처리.
3. **Binding:** 유닛의 `Stat` 데이터를 UI `Text`에 연결하는 매핑 함수 구현.
4. **Sprite:** AD(칼), AP(지팡이), AS(활/곡궁), DEF(방패) 등 직관적인 아이콘 리소스 준비.
5. **Raycast:** 3D 월드 상의 몬스터 클릭 시, `Physics.Raycast`로 감지하여 해당 몬스터 정보 띄우기 구현.