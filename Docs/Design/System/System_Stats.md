# [System] 스탯 및 전투 공식 (Stats & Combat Formulas)

## 1. 개요 (Overview)

본 문서는 유닛(Tower)과 몬스터(Enemy)의 능력치 정의, 데미지 산출 공식, 그리고 마나 시스템의 작동 원리를 규정한다.
TFT(Teamfight Tactics)의 직관적인 **'방어력 감쇄 공식'**과 **'공속 기반 스킬 쿨타임'** 시스템을 채택하여, 운(뽑기)과 전략(배치/조합)이 조화로운 밸런싱을 목표로 한다.

---

## 2. 스탯 명세 (Stat Specifications)

### 2.1 몬스터 (Monster)

방어적 능력치에 특화되어 있으며, 웨이브가 진행될수록 기하급수적으로 성장한다.

| 카테고리 | 스탯 명 (Code) | 설명 | 초기값 예시 |
| --- | --- | --- | --- |
| **생존** | **HP** (Health) | 생명력. 0이 되면 사망. | 100 ~ ∞ |
| **방어** | **DEF** (Armor) | 물리 공격(AD)에 대한 저항력. | 0 ~ 300 |
| **방어** | **MR** (Magic Resist) | 마법 공격(AP)에 대한 저항력. | 0 ~ 300 |
| **이동** | **MS** (Move Speed) | 초당 이동 거리 (Grid Unit/sec). | 2.0 (보통) |
| **제어** | **Tenacity** (강인함) | CC기(기절, 둔화) 지속 시간 감소율 (%). | 0% (보스 50%) |

### 2.2 유닛 (Unit)

공격적 능력치와 스킬 사용을 위한 마나를 보유한다.

| 카테고리 | 스탯 명 (Code) | 설명 | 초기값 예시 |
| --- | --- | --- | --- |
| **공격** | **AD** (Attack Damage) | 평타 및 물리 스킬의 기본 데미지. | 50 |
| **공격** | **AP** (Ability Power) | 스킬 데미지 증폭 계수 (기본 100%). | 100 (%) |
| **속도** | **AS** (Attack Speed) | 초당 공격 횟수. (스킬 쿨타임에 직접 영향) | 0.7 |
| **거리** | **Range** | 공격 사거리. (1=근접, 4=원거리) | 1 ~ 4 |
| **마나** | **Max MP** | 스킬 발동에 필요한 마나 총량. | 40 ~ 150 |
| **증폭** | **Dmg Amp** | 최종 데미지를 %단위로 추가 증폭. | 0 (%) |
| **치명** | **Crit Rate** | 공격 시 치명타가 터질 확률. | 25 (%) |
| **치명** | **Crit Dmg** | 치명타 발동 시 적용되는 배율. | 150 (%) |
| **관통** | **DEF Pen** | 적의 방어력/마법저항력을 무시하는 비율. | 0 (%) |

---

## 3. 전투 공식 (Combat Formulas)

### 3.1 방어 효율 (Defense Mechanics)

방어력(DEF/MR) 수치는 점감 효과(Diminishing Return) 없이, **유효 체력(Effective Health)**을 선형적으로 증가시킨다.

* **해석:**
* 방어력 **0**: 데미지 100% 들어옴 (True Damage).
* 방어력 **100**: 데미지 50% 들어옴 (체력 2배 효과).
* 방어력 **300**: 데미지 25% 들어옴 (체력 4배 효과).



### 3.2 최종 데미지 산출 (The Pipeline)

공격이 적중하는 순간 서버에서 계산되는 순서도이다.

1. **기본 데미지 계산 (Base):**
* 평타: `AD`
* 스킬: `BaseSkillDmg + (AP계수 * AP%)`


2. **치명타 판정 (Crit):**
* `Random(0, 100) < Crit Rate` ? `Damage * Crit Dmg` : `Damage`


3. **피해 증폭 (Amp):**
* `Damage * (1 + Dmg Amp%)`


4. **방어력 적용 (Mitigation):**
* **관통 적용:** `TargetDef = Enemy.Def * (1 - Unit.Pen%)`
* **감쇄 적용:** `FinalDamage = Damage * (100 / (100 + TargetDef))`



> **[최종 공식 요약]**
> `Final = (AD * Crit * Amp) * (100 / (100 + (Def * (1-Pen))))`

---

## 4. 마나 시스템 (Mana System)

스킬 쿨타임을 시간(초)이 아닌 **공격 횟수**로 제어하여, 공속(AS) 스탯의 가치를 극대화한다.

### 4.1 동작 원리

1. **초기화:** 유닛 배치/라운드 시작 시 MP는 항상 **0**에서 시작한다. (특정 아이템 제외)
2. **충전 (On Attack):** 기본 공격 1회 적중 시 **고정 10 MP**를 회복한다.
* *공식:* `CurrentMP += 10`
* *예시:* MaxMP가 60인 유닛은 평타 6대를 때려야 스킬을 쓴다.


3. **발동 (Cast):**
* 조건: `CurrentMP >= MaxMP`
* 즉시 스킬 시전 애니메이션 재생 및 효과 발동.


4. **리셋 (Reset):**
* 스킬 발동 즉시 `CurrentMP = 0`으로 초기화된다.
* **초과분 삭제:** 만약 58/60에서 평타(+10)를 쳐서 68이 되어도, 스킬 사용 후엔 0이 된다. (TFT 방식)


5. **마나 락 (Mana Lock):**
* 스킬 시전 시간(Casting Time) 동안에는 평타를 치지 못하므로 마나가 차지 않는다.



---

## 5. 성장 및 밸런싱 (Growth & Balance)

### 5.1 유닛 등급별 성장 (Star Scaling)

같은 유닛 3개를 합쳐 상위 등급이 되었을 때의 스탯 변화.

| 스탯 | 1성 (Base) | 2성 (Silver) | 3성 (Gold) | 비고 |
| --- | --- | --- | --- | --- |
| **AD / HP** | **100%** | **180%** (1.8배) | **324%** (1.8²) | 공격력/체력 대폭 증가 |
| **스킬 데미지** | **100%** | **150~200%** | **300~500%** | 스킬셋에 따라 차등 적용 |
| **AS / Range** | 변화 없음 | 변화 없음 | 변화 없음 | 기본 스펙 유지 |
| **Max MP** | 변화 없음 | 변화 없음 | 변화 없음 | 스킬 빈도 유지 |

### 5.2 몬스터 웨이브 밸런싱

* **HP:** `BaseHP * (1.15 ^ (Wave - 1))` (15%씩 복리 증가)
* **DEF/MR:**
* 1~10R: **0** (데미지 100% 박힘)
* 11~20R: **20 ~ 50** (약간 단단함)
* 21R~: **100+** (관통 아이템이나 스킬 필요)



---

## 6. 데이터 구조 (C# Implementation)

`Shared.Logic` 프로젝트에 포함될 데이터 구조 제안.

```csharp
[Serializable]
public struct UnitStat
{
    // [Offensive]
    public float AD;           // 공격력
    public float AP;           // 주문력 (1.0 = 100%)
    public float AS;           // 공격속도 (Attacks Per Sec)
    public float Range;        // 사거리 (Grid)
    
    // [Critical & Amp]
    public float CritRate;     // 치명타 확률 (0.25 = 25%)
    public float CritDmg;      // 치명타 배율 (1.5 = 150%)
    public float DmgAmp;       // 피해 증폭 (0.1 = 10%)
    public float Penetration;  // 방어 관통 (0.3 = 30%)

    // [Mana]
    public float MaxMP;        // 최대 마나
    public const float MPPerHit = 10.0f; // 상수
}

[Serializable]
public struct MonsterStat
{
    public float MaxHP;
    public float Def;          // 물리 방어
    public float Mr;           // 마법 방어
    public float MoveSpeed;    // 이동 속도
    public float Tenacity;     // 강인함 (0.0 ~ 1.0)

    // 데미지 감소율 계산 헬퍼
    public float CalcMitigation(float penetration = 0)
    {
        float effectiveDef = Def * (1.0f - penetration);
        if (effectiveDef < 0) effectiveDef = 0;
        return 100.0f / (100.0f + effectiveDef);
    }
}

```
게임의 밸런스를 좌우하는 3가지 핵심 데이터 파일(`constants.json`, `units.json`, `waves.json`)의 구조와 예시입니다.

### 1. 전역 상수 설정 (global_constants.json)

하드코딩을 피하고 게임의 기본 규칙을 제어하는 설정 파일입니다.

```json
{
  "mana_system": {
    "mp_per_attack": 10.0,
    "starting_mp": 0.0
  },
  "star_scaling": {
    "hp_ad_multiplier": [ 1.0, 1.8, 3.24 ],
    "skill_multiplier": [ 1.0, 1.5, 3.0 ] 
  },
  "combat_formulas": {
    "defense_constant": 100.0,
    "crit_base_damage": 1.5,
    "max_attack_speed_cap": 2.5
  }
}

```

* **활용:** `1.8`이나 `3.24` 같은 수치를 코드에 박지 않고 여기서 불러와 계산합니다. 나중에 "3성 너무 센데?" 싶으면 `3.24` -> `3.0`으로 여기서만 고치면 됩니다.

---

### 2. 유닛 스탯 데이터 (units.json)

각 유닛의 **1성 기준(Base)** 스탯입니다. 2성, 3성 스탯은 위 `global_constants`의 승수를 곱해 계산합니다.

```json
[
  {
    "id": 1001,
    "name": "궁수 (Archer)",
    "class_type": "Physical",
    "stats": {
      "hp": 500,
      "ad": 55,
      "ap": 100,
      "as": 0.75,
      "range": 4,
      "def_pen": 0.0,
      "crit_rate": 0.25,
      "crit_dmg": 1.5
    },
    "mana": {
      "max_mp": 60,
      "start_mp": 0
    },
    "skill_id": "SK_Arrow_Rain"
  },
  {
    "id": 1002,
    "name": "마법사 (Mage)",
    "class_type": "Magical",
    "stats": {
      "hp": 450,
      "ad": 40,
      "ap": 100,
      "as": 0.6,
      "range": 3,
      "def_pen": 0.0,
      "crit_rate": 0.1,
      "crit_dmg": 1.3
    },
    "mana": {
      "max_mp": 90,
      "start_mp": 20
    },
    "skill_id": "SK_Fireball"
  }
]

```

* **MP 설계:** 마법사는 쿨타임이 긴 대신(MaxMP 90, 평타 9대), 스킬 한 방이 강력하도록 설계된 예시입니다.

---

### 3. 몬스터 및 웨이브 데이터 (waves.json)

각 웨이브에 등장할 몬스터의 스펙과 등장 규칙입니다.
TFT처럼 몬스터의 스탯을 직접 적어주거나, 기본 몬스터 ID에 `stat_multiplier`를 적용하는 방식을 사용합니다.

```json
{
  "monster_definitions": [
    {
      "id": 2001,
      "name": "Slime",
      "type": "Normal",
      "base_stats": { "hp": 100, "def": 0, "mr": 0, "ms": 2.0, "tenacity": 0.0 }
    },
    {
      "id": 2002,
      "name": "Iron Golem",
      "type": "Normal",
      "base_stats": { "hp": 800, "def": 50, "mr": 10, "ms": 1.5, "tenacity": 0.2 }
    },
    {
      "id": 3001,
      "name": "Boss Orc",
      "type": "Boss",
      "base_stats": { "hp": 5000, "def": 30, "mr": 30, "ms": 1.8, "tenacity": 0.5 }
    }
  ],
  "waves": [
    {
      "wave_index": 1,
      "monster_id": 2001,
      "count": 30,
      "spawn_interval": 0.8,
      "stat_multiplier": { "hp": 1.0, "def": 1.0 }
    },
    {
      "wave_index": 10,
      "is_boss_wave": true,
      "monster_id": 3001,
      "count": 1,
      "spawn_interval": 0,
      "stat_multiplier": { "hp": 1.0, "def": 1.0 }
    },
    {
      "wave_index": 11,
      "monster_id": 2002,
      "count": 40,
      "spawn_interval": 1.0,
      "stat_multiplier": { "hp": 1.2, "def": 1.0 } 
    }
  ]
}

```

* **stat_multiplier 활용:** * 11라운드에 나오는 `Iron Golem`은 기본 스탯보다 체력이 1.2배 높게 설정되었습니다.
* 이를 통해 몬스터 종류를 무한정 늘리지 않고도, **"1라운드 슬라임"**과 **"50라운드 슬라임"**의 스펙을 다르게 설정할 수 있습니다.



---

### 💡 데이터 로드 로직 (C# Tip)

`Shared.Logic`에서 이 JSON을 로드할 때의 흐름입니다.

```csharp
// 1. JSON 로드
var waveData = JsonLoader.Load<WaveData>("waves.json");
var currentWave = waveData.Waves[currentWaveIndex];

// 2. 몬스터 기본 정보 찾기
var baseMonster = waveData.MonsterDefinitions.Find(m => m.Id == currentWave.MonsterId);

// 3. 최종 스탯 계산 (팩토리 패턴)
MonsterStat finalStat = new MonsterStat();
finalStat.MaxHP = baseMonster.BaseStats.HP * currentWave.StatMultiplier.HP;
finalStat.Def = baseMonster.BaseStats.Def * currentWave.StatMultiplier.Def;
// ... 나머지 적용

// 4. 몬스터 소환
SpawnMonster(finalStat);

```

---

## 7. 클라이언트 표현 (UI/UX)

시스템의 복잡함을 유저에게 직관적으로 전달하기 위한 필수 요소.

1. **데미지 텍스트 (Floating Text):**
* **물리 피해:** 빨간색 숫자.
* **마법 피해:** 파란색/보라색 숫자.
* **치명타:** 크기가 1.5배 크고, 느낌표(!)가 붙은 강조된 폰트.
* **고정 피해(True Dmg):** 하얀색 숫자.


2. **스탯 정보창:**
* 유닛 클릭 시 팝업에 AD, AP, AS, Range, Crit, MP를 아이콘과 함께 표시.


3. **마나 바 (Mana Bar):**
* 유닛 체력바(HP) 바로 아래에 **파란색(또는 노란색) 게이지**로 표시.
* 스킬 사용 가능 시 반짝이는 이펙트(Glow) 추가.



---

### 📝 개발 체크리스트

* [ ] **Data:** `UnitStat`, `MonsterStat` 구조체 작성 (Shared.Logic).
* [ ] **Logic:** `CombatCalculator` 클래스 구현 (데미지 공식 적용).
* [ ] **Logic:** 마나 충전(평타) 및 초기화(스킬) 로직 구현.
* [ ] **UI:** 몬스터 방어력에 따른 데미지 감소가 제대로 적용되는지 로그 확인.
* [ ] **Balance:** 1성 유닛의 DPS와 1라운드 몬스터 HP 간의 TTK(Time To Kill) 테스트.