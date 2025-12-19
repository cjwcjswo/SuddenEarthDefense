# [System] 레벨 및 경험치 시스템 (Level & XP System)

## 1\. 개요 (Overview)

플레이어의 \*\*레벨(Level)\*\*은 게임의 진행 흐름(Early, Mid, Late Game)을 제어하는 척도이다.
레벨이 오를수록 \*\*배치 가능한 유닛 수(인구수)\*\*가 증가하고, 상점에서 **고등급 유닛이 등장할 확률**이 높아진다.

-----

## 2\. 레벨별 경험치 테이블 (XP Table)

### 2.1 경험치 곡선 (XP Curve)

  * **초기 레벨:** 게임 시작 시 **Lv 3**부터 시작한다. (Lv 1, 2는 튜토리얼이 없다면 생략)
  * **최대 레벨:** **Lv 9** (일반적인 전략의 한계점).
  * **데이터 관리:** 아래 수치는 밸런스 패치에 따라 자주 변경되므로, 하드코딩하지 않고 `LevelData.json`에서 로드한다.

| 레벨 (Level) | 다음 레벨 필요 XP | 누적 XP (Total) | 최대 인구수 | 주요 전략 |
| :---: | :---: | :---: | :---: | :--- |
| **Lv 3** | **6** | 0 | 3 | 초반 빌드업 |
| **Lv 4** | **10** | 6 | 4 | |
| **Lv 5** | **20** | 16 | 5 | 1코스트 3성작 or 리롤 |
| **Lv 6** | **36** | 36 | 6 | 중반 운영의 핵심 |
| **Lv 7** | **56** | 72 | 7 | 4코스트 유닛 확보 |
| **Lv 8** | **80** | 128 | 8 | 덱 완성 단계 |
| **Lv 9** | **-** (Max) | 208 | 9 | 고벨류(5코스트) 도배 |

> *참고: 필요 XP 수치는 TFT 시즌별 데이터를 참고하여 임의 설정함.*

-----

## 3\. 경험치 획득 규칙 (Acquisition Rules)

### 3.1 라운드 보상 (Passive)

  * **규칙:** 매 라운드(전투)가 종료되고 다음 준비 단계가 시작될 때, 모든 플레이어는 **+2 XP**를 자동으로 획득한다.
  * **자동 레벨업:** 라운드 보상으로 인해 XP가 최대치를 넘기면 즉시 레벨업 처리된다.

### 3.2 경험치 구매 (Active / Buy XP)

  * **비용:** **4 Gold**를 소모하여 **4 XP**를 획득한다. (TFT 국룰)
  * **조작:**
      * 상점 패널의 [경험치 구매] 버튼 클릭 (단축키: **F**).
  * **예외 처리:**
      * **골드 부족:** 구매 불가.
      * **최대 레벨 도달:** 구매 버튼 비활성화 (Max Level 표시).
      * **오버플로우 (Overflow):**
          * 예: Lv 4 (XP 8/10) 상태에서 구매 시 → 4 XP 추가 → 총 12 XP.
          * 결과: Lv 5 (XP 2/20) 상태가 됨. (남은 XP는 다음 레벨 게이지로 이월)

-----

## 4\. 레벨업 효과 (Level Up Effects)

레벨업이 발생하는 순간(서버 로직) 즉시 적용되어야 하는 효과들이다.

1.  **인구수 증가 (Population Cap Increase):**
      * `MaxUnitCount`가 현재 레벨과 동기화됨.
      * 대기석에서 필드로 유닛을 추가로 배치할 수 있게 됨.
2.  **상점 확률 변경 (Shop Tier Rate):**
      * **다음번 상점 갱신(리롤/라운드 시작)** 부터 변경된 레벨의 확률 테이블이 적용됨.
      * *(주의: 레벨업을 한다고 현재 열려있는 상점이 즉시 바뀌지는 않음)*
3.  **시각/청각 피드백:**
      * 플레이어 초상화 주변에서 화려한 빛 기둥/폭죽 이펙트.
      * 전체 알림 메시지 (옵션): "OOO님이 7레벨을 달성했습니다\!"

-----

## 5\. UI/UX 상세 기획

### 5.1 경험치 바 (XP Bar)

  * **위치:** 플레이어 초상화 하단 또는 상점 패널 좌측.
  * **형태:** 원형(Circular) 또는 선형(Linear) 게이지.
  * **표시 정보:**
      * 현재 레벨 (큰 숫자).
      * 현재 XP / 필요 XP (예: `14 / 20`).
      * 마우스 오버 시: "다음 레벨까지 N XP 필요 (구매 N회)" 툴팁 제공.

### 5.2 구매 버튼 피드백

  * **구매 가능:** 버튼 활성화, 비용(4G) 표시.
  * **레벨업 임박:** 구매 한 번으로 레벨업이 가능한 경우, 경험치 바가 반짝이거나 "Level Up\!" 텍스트가 미리보여짐 (유도).

-----

## 6\. 데이터 구조 및 로직 (Technical Spec)

### 6.1 데이터 테이블 (JSON)

`Shared.Logic` 프로젝트 내 리소스로 포함.

```json
[
  { "level": 3, "req_xp": 6,  "tier_rates": [75, 25, 0, 0, 0] },
  { "level": 4, "req_xp": 10, "tier_rates": [55, 30, 15, 0, 0] },
  ...
]
```

### 6.2 핵심 로직 클래스 (Shared.Logic)

```csharp
public class LevelSystem
{
    private int _currentLevel = 3;
    private int _currentXP = 0;
    
    // XP 추가 및 레벨업 처리 (재귀 호출 지원)
    public void AddXP(int amount)
    {
        if (_currentLevel >= MaxLevel) return;

        _currentXP += amount;
        int reqXP = GetRequiredXP(_currentLevel);

        while (_currentXP >= reqXP)
        {
            _currentXP -= reqXP; // XP 차감
            _currentLevel++;     // 레벨 상승
            OnLevelUp?.Invoke(_currentLevel); // 이벤트 발생

            // 만레벨 도달 시 XP 0 처리
            if (_currentLevel >= MaxLevel) {
                _currentXP = 0;
                break;
            }
            reqXP = GetRequiredXP(_currentLevel);
        }
    }
}
```

### 6.3 패킷 설계 (Protobuf)

**[요청] 경험치 구매**

  * `C_ShopAction` 패킷의 `BuyXP` 타입 사용 (System\_Shop.md 참고).

**[응답] 플레이어 스탯 업데이트 (S\_PlayerStatUpdate)**

  * 골드, 경험치, 레벨 등 자주 바뀌는 수치를 통합해서 보냄.

<!-- end list -->

```protobuf
message S_PlayerStatUpdate {
    int32 player_id = 1;
    int32 level = 2;
    int32 current_xp = 3;
    int32 max_xp = 4; // UI 편의를 위해 함께 전송
    int32 gold = 5;
}
```

-----

## 7\. 연관 시스템 (Dependencies)

  * **System\_Shop.md:**
      * 상점 리롤 시 `PlayerLevel`을 참조하여 `GetTierProbability(level)` 함수를 호출해야 함.
      * 경험치 구매 기능(Buy XP)이 상점 UI에 포함됨.
  * **System\_Field.md:**
      * 유닛 배치 시 `MaxUnitCount`를 `PlayerLevel` 값으로 제한하는 로직 필요.

-----

### 📝 개발 체크리스트

  - [ ] `LevelData.json` 작성 및 파싱 로더 구현.
  - [ ] `AddXP` 로직 구현 (오버플로우 및 연쇄 레벨업 테스트).
  - [ ] 경험치 구매 버튼(F키) 입력 처리 및 골드 차감 연동.
  - [ ] 라운드 종료 시 패시브 XP(+2) 지급 로직 구현.
  - [ ] 레벨업 시 인구수 제한이 즉시 풀리는지 테스트.