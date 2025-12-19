# [System] 유닛 디자인 및 스킨 시스템 (Unit Design & Skin System)

## 1. 개요 (Overview)

본 문서는 유닛의 **시각적 구성 요소(모델, 초상화, 애니메이션)**와 **성장/스킨에 따른 변화 규칙**, 그리고 전투 시 **AI 동작**을 정의한다.
유닛은 게임의 핵심 상품이자 전투의 주체이므로, **시각적 만족감(Visual Satisfaction)**과 **명확한 전투 판정(Clear Logic)**을 동시에 충족해야 한다.

---

## 2. 시각적 명세 (Visual Specifications)

유닛을 구성하는 3대 시각 요소는 **3D 모델(Model)**, **초상화(Portrait)**, **애니메이션(Animation)**이다.

### 2.1 등급별 모델 진화 (Model Evolution)

오토체스 장르의 핵심 재미인 "합성 시 강해 보이는 연출"을 위해, **성장(별)** 등급별로 별도의 3D 모델(FBX) 또는 파츠를 사용한다.

| 등급 | 컨셉 키워드 | 디자인 가이드 | 모델링 예시 (궁수) |
| --- | --- | --- | --- |
| **1성 (★1)** | **기본 (Basic)** | 초기 복장. 무기와 방어구가 낡거나 평범함. | 훈련병 복장, 나무 활 |
| **2성 (★2)** | **숙련 (Elite)** | 정규군 복장. 갑옷이 추가되고 무기가 세련됨. | 가죽 갑옷, 철제 활, 투구 장착 |
| **3성 (★3)** | **각성 (Legend)** | 영웅급 복장. 화려한 망토, 빛나는 무기, **전용 오라(Aura)**. | 황금 갑옷, 빛나는 활, 어깨 견장 |

* **구현 방식:** 합성 시 기존 객체를 파괴(Pool Return)하고 상위 등급 Prefab을 생성.
* **Scale Up:** 등급 상승 시 모델 크기를 **1.0 → 1.2 → 1.4** 배로 키워 위압감 부여.

### 2.2 초상화 시스템 (Portrait System)

UI(상점, 정보창, 전투 통계)에 표시되는 2D 이미지이다.

* **고유성 규칙:** 초상화는 **유닛 고유의 이미지**를 사용한다.
* **등급 불변:** 유닛이 1성 → 2성 → 3성으로 진화해도 **초상화는 변하지 않는다.** (인지 혼란 방지 및 리소스 최적화)
* **스킨 종속:** 단, **스킨(Skin)을 변경하면 초상화도 해당 스킨 컨셉에 맞게 변경**된다.

### 2.3 애니메이션 규격 (Animation Set)

모든 유닛은 공통적으로 아래 4가지 기본 애니메이션을 보유해야 한다.

| 애니메이션 | 상태명 (State) | 설명 및 트리거 | 루프(Loop) |
| --- | --- | --- | --- |
| **기본** | `Idle` | 전투 대기 상태. 숨쉬기 및 가벼운 무기 움직임. | O |
| **공격** | `Attack` | 일반 공격. 투사체 발사 타이밍(Event) 포함. 공속에 따라 배속 재생. | X |
| **스킬** | `Skill` | 마나 충전 완료 시 발동. 화려한 연출과 긴 동작. | X |
| **춤** | `Dance` | 승리 포즈 또는 상호작용. (플레이어가 특정 조작 시 재생 가능) | O |

---

## 3. 스킨 시스템 (Skin System / BM)

유저가 유료 재화(보석 등)로 구매하여 유닛의 외형을 변경하는 시스템이다.

### 3.1 스킨 적용 규칙

1. **스킨 소유:** 계정 단위로 귀속 (영구 소장).
2. **적용 시점:** 게임 시작 전 '덱 편성' 또는 '도감'에서 선택.
3. **변경 범위:**
* **모델:** 1~3성 모델이 스킨 컨셉에 맞춰 모두 변경됨.
* **초상화:** 스킨 전용 일러스트로 변경됨.
* **투사체/이펙트:** 공격 및 스킬 이펙트가 테마에 맞춰 변경됨.



### 3.2 예시: [해변의 파티] 궁수 스킨

* **초상화:** 선글라스를 끼고 윙크하는 궁수 (등급 무관 동일).
* **모델:**
* 1성: 물안경 쓴 궁수 (물총)
* 2성: 오리 튜브를 낀 궁수 (쌍물총)
* 3성: 서핑보드를 탄 화려한 궁수 (하이드로 펌프)


* **애니메이션:** `Dance` 동작이 훌라춤으로 변경.

---

## 4. 전투 AI 및 사거리 로직 (Combat Behavior)

유닛은 배치된 좌표(Tile)에 고정되어 있으며, 사거리 내 적을 자동 공격한다.

### 4.1 상태 머신 (FSM)

1. **IDLE:** 타겟 없음. `Idle` 애니메이션 재생. 매 프레임 적 탐색.
2. **ATTACK:** 타겟 포착. 적을 향해 회전 후 `Attack` 애니메이션 재생. 공격 후 쿨타임 대기.
3. **SKILL:** 마나 MAX. `Skill` 애니메이션 재생. 마나 0 초기화.

### 4.2 타겟팅 우선순위

1. **Range Check:** 사거리(Grid) 내에 있는 몬스터.
2. **Distance to Goal:** 사거리 내 적 중, **도착지(골인 지점)에 가장 가까운 적**.

---

## 5. 데이터 구조 및 리소스 매핑 (Data Structure)

유니티 클라이언트에서 **[유닛ID + 스킨ID]** 조합으로 모델과 초상화를 로드하기 위한 JSON 구조.

### 5.1 유닛 비주얼 테이블 (unit_skins.json)

```json
{
  "unit_visuals": [
    {
      "unit_id": 1001,
      "name": "Archer",
      "skins": [
        {
          "skin_id": "DEFAULT",
          "is_default": true,
          "portrait_path": "Sprites/Portraits/1001_Default",
          "models": {
            "1": "Prefabs/Units/1001/Default_T1",
            "2": "Prefabs/Units/1001/Default_T2",
            "3": "Prefabs/Units/1001/Default_T3"
          },
          "projectile": "Prefabs/VFX/Arrow_Basic"
        },
        {
          "skin_id": "SUMMER",
          "name": "Beach Archer",
          "is_default": false,
          "portrait_path": "Sprites/Portraits/1001_Summer", 
          "models": {
            "1": "Prefabs/Units/1001/Summer_T1",
            "2": "Prefabs/Units/1001/Summer_T2",
            "3": "Prefabs/Units/1001/Summer_T3"
          },
          "projectile": "Prefabs/VFX/Water_Gun"
        }
      ]
    }
  ]
}

```

---

## 6. 클라이언트 구현 가이드 (Unity Implementation)

### 6.1 UnitVisualController.cs

외형 관리 및 애니메이션 제어.

```csharp
public class UnitVisualController : MonoBehaviour
{
    private Animator _animator;

    // 리소스 로드 (모델 & 초상화)
    public void LoadVisual(int unitId, string skinId, int starTier)
    {
        SkinData data = SkinManager.GetSkinData(unitId, skinId);

        // 1. 모델(Prefab) 교체
        string modelPath = data.models[starTier];
        GameObject model = ResourceManager.Instantiate(modelPath, transform);
        
        // 2. 애니메이터 캐싱
        _animator = model.GetComponent<Animator>();

        // 3. 스케일 조정
        float scale = 1.0f + ((starTier - 1) * 0.2f);
        transform.localScale = Vector3.one * scale;
    }

    // 애니메이션 트리거
    public void PlayAnim(UnitState state)
    {
        if(_animator == null) return;

        switch(state)
        {
            case UnitState.Idle: _animator.SetTrigger("DoIdle"); break;
            case UnitState.Attack: _animator.SetTrigger("DoAttack"); break;
            case UnitState.Skill: _animator.SetTrigger("DoSkill"); break;
            case UnitState.Dance: _animator.SetTrigger("DoDance"); break;
        }
    }
}

```

### 6.2 UI 연동

상점이나 인게임 정보창에서는 `portrait_path`를 통해 2D 이미지를 로드하여 `Image` 컴포넌트에 할당한다.

---

### 📝 개발 체크리스트

1. **리소스:** 캐릭터 1종당 3개의 모델(Tier 1~3)과 1개의 초상화 이미지 준비.
2. **애니메이션:** `Animator Controller`에 4개 State(Idle, Attack, Skill, Dance) 생성 및 Transition 연결.
3. **데이터:** `unit_skins.json`에 `portrait_path` 필드가 포함되었는지 확인.
4. **UI:** 유닛 진화(1성+1성+1성) 시, 모델은 커지지만 UI상의 초상화는 그대로인지 확인.
5. **BM:** 스킨 변경 시 모델과 초상화가 동시에 바뀌는지 테스트.