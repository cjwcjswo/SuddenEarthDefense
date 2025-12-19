# Unity Prefab 설정 가이드 - 유닛 시스템

## 개요

이 문서는 유닛 Prefab 구조 개선 후, Unity 에디터에서 UnitPrefab과 등급별 모델 Prefab을 설정하는 방법을 설명합니다.

## Prefab 구조 개요

### UnitPrefab (기본 프리팹)
- 모든 게임 로직 컴포넌트 포함
- 등급별 모델이 동적으로 로드됨
- 한 번만 설정하면 모든 유닛에 재사용 가능

### 등급별 모델 Prefab
- 순수 3D 모델만 포함 (MeshFilter, MeshRenderer, Animator)
- 컴포넌트 중복 설정 불필요
- 새 스킨 추가 시 모델만 교체하면 됨

---

## 1. UnitPrefab 설정

### 1.1 기본 GameObject 생성

1. **Hierarchy에서 빈 GameObject 생성**
   - Hierarchy 우클릭 → `Create Empty`
   - 이름: `UnitPrefab`

2. **Transform 설정**
   - Position: `(0, 0, 0)`
   - Rotation: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

### 1.2 필수 컴포넌트 추가

1. **UnitView 컴포넌트**
   - `UnitPrefab` 선택
   - `Add Component` → `UnitView` 검색 및 추가
   - Inspector 설정:
     - Star Level Text: (선택사항) 하위에 TextMeshPro 추가 후 할당

2. **UnitVisualController 컴포넌트**
   - `Add Component` → `UnitVisualController` 추가
   - Inspector 설정:
     - Model Container: (자동 생성되지만 수동 할당 가능)
     - Projectile Spawn Point: (선택사항)
     - Skill Effect Point: (선택사항)

3. **UnitCombatController 컴포넌트**
   - `Add Component` → `UnitCombatController` 추가
   - Inspector 설정:
     - Target Search Interval: `0.1` (기본값)
     - Projectile Speed: `10` (기본값)
     - Projectile Lifetime: `5` (기본값)
   - **중요**: 초기에는 비활성화 상태로 두기 (필드 배치 시 자동 활성화)

4. **BoxCollider (선택사항)**
   - 드래그 감지용
   - `Add Component` → `Box Collider`
   - Size: `(1, 2, 1)` (유닛 크기에 맞게 조정)
   - Is Trigger: `false`

### 1.3 하위 GameObject 생성

1. **ModelContainer 생성**
   - `UnitPrefab` 우클릭 → `Create Empty`
   - 이름: `ModelContainer`
   - Transform:
     - Local Position: `(0, 0, 0)`
     - Local Rotation: `(0, 0, 0)`
     - Local Scale: `(1, 1, 1)`
   - **UnitVisualController의 Model Container 필드에 할당**

2. **ProjectileSpawnPoint 생성 (선택사항)**
   - `UnitPrefab` 우클릭 → `Create Empty`
   - 이름: `ProjectileSpawnPoint`
   - Transform:
     - Local Position: `(0, 1, 0.5)` (모델 앞쪽)
     - Local Rotation: `(0, 0, 0)`
     - Local Scale: `(1, 1, 1)`
   - **UnitVisualController의 Projectile Spawn Point 필드에 할당**

3. **SkillEffectPoint 생성 (선택사항)**
   - `UnitPrefab` 우클릭 → `Create Empty`
   - 이름: `SkillEffectPoint`
   - Transform:
     - Local Position: `(0, 1, 0)` (유닛 위치)
     - Local Rotation: `(0, 0, 0)`
     - Local Scale: `(1, 1, 1)`
   - **UnitVisualController의 Skill Effect Point 필드에 할당**

4. **StarLevelText 생성 (선택사항)**
   - `UnitPrefab` 우클릭 → `UI` → `Text - TextMeshPro`
   - 이름: `StarLevelText`
   - Transform:
     - Local Position: `(0, 2, 0)` (유닛 위쪽)
     - Local Rotation: `(0, 0, 0)`
     - Local Scale: `(0.01, 0.01, 0.01)` (월드 스케일 조정)
   - TextMeshPro 설정:
     - Text: `★`
     - Font Size: `20`
     - Alignment: Center
     - Color: Yellow
   - **UnitView의 Star Level Text 필드에 할당**

### 1.4 Prefab으로 저장

1. **Project 창에서 Prefab 폴더 생성**
   - `Assets/_Project/Prefabs/Units/` 폴더 생성

2. **UnitPrefab을 Prefab으로 저장**
   - Hierarchy의 `UnitPrefab`을 `Assets/_Project/Prefabs/Units/UnitPrefab.prefab`으로 드래그
   - Hierarchy에서 원본 삭제

3. **FieldManager에 할당**
   - `FieldManager` Inspector의 `Unit Prefab` 필드에 `UnitPrefab` 할당

---

## 2. 등급별 모델 Prefab 설정

### 2.1 3D 모델 Import

1. **FBX 파일 Import**
   - 3D 모델 파일을 `Assets/_Project/Models/` 폴더에 Import
   - Import Settings 확인:
     - Scale Factor: 모델 크기에 맞게 조정
     - Animation Type: Human 또는 Generic (애니메이션 사용 시)

### 2.2 모델 Prefab 생성

1. **Scene에 모델 배치**
   - Import된 모델을 Hierarchy로 드래그
   - 이름: `Default_T1` (등급에 따라 T1, T2, T3)

2. **Animator 컴포넌트 추가**
   - 모델 선택
   - `Add Component` → `Animator`
   - Animator Controller 할당:
     - `Assets/_Project/Animators/UnitAnimatorController.controller` 생성
     - 또는 기존 Controller 사용

3. **Animator Controller 설정**
   - Animator Controller 창 열기
   - States 생성:
     - `Idle` (기본 상태, Loop: true)
     - `Attack` (Loop: false)
     - `Skill` (Loop: false)
     - `Dance` (Loop: true)
   - Parameters 생성:
     - `DoIdle` (Trigger)
     - `DoAttack` (Trigger)
     - `DoSkill` (Trigger)
     - `DoDance` (Trigger)
   - Transitions 설정:
     - Any State → Attack (DoAttack 트리거)
     - Any State → Skill (DoSkill 트리거)
     - Any State → Dance (DoDance 트리거)
     - Attack → Idle (Exit Time 체크)
     - Skill → Idle (Exit Time 체크)
     - Dance → Idle (수동 전환)

4. **Animation Events 추가 (선택사항)**
   - Attack 애니메이션 클립 선택
   - Animation 창에서 이벤트 추가:
     - 시간: 발사 타이밍 (예: 0.3초)
     - Function: `OnAttackAnimationEvent`
     - Object: (UnitCombatController가 있는 GameObject)
   - Skill 애니메이션 클립 선택:
     - 시간: 이펙트 타이밍 (예: 0.5초)
     - Function: `OnSkillAnimationEvent`

5. **ProjectileSpawnPoint 추가 (선택사항)**
   - 모델에 특정 발사 위치가 있는 경우:
     - 모델의 적절한 위치에 빈 GameObject 생성
     - 이름: `ProjectileSpawnPoint`
     - 예: 활의 화살 위치, 총의 총구 위치 등

6. **SkillEffectPoint 추가 (선택사항)**
   - 모델에 특정 스킬 이펙트 위치가 있는 경우:
     - 모델의 적절한 위치에 빈 GameObject 생성
     - 이름: `SkillEffectPoint`
     - 예: 손의 위치, 무기의 위치 등

### 2.3 Prefab으로 저장

1. **폴더 구조 생성**
   - `Assets/_Project/Prefabs/Models/[UnitID]/[SkinID]/` 폴더 생성
   - 예: `Assets/_Project/Prefabs/Models/1001/Default/`

2. **Prefab으로 저장**
   - Hierarchy의 모델을 해당 폴더로 드래그
   - 이름: `Default_T1.prefab`, `Default_T2.prefab`, `Default_T3.prefab`
   - Hierarchy에서 원본 삭제

3. **Resources 폴더로 이동**
   - Prefab을 `Assets/Resources/Prefabs/Units/[UnitID]/[SkinID]/` 폴더로 이동
   - 또는 UnitSkinTable.json의 경로와 일치하도록 설정

---

## 3. UnitSkinTable.json 경로 설정

### 3.1 Resources 경로 규칙

Unity의 `Resources.Load()`는 `Assets/Resources/` 폴더를 기준으로 경로를 지정합니다.

**예시:**
- Prefab 위치: `Assets/Resources/Prefabs/Units/1001/Default_T1.prefab`
- JSON 경로: `"Prefabs/Units/1001/Default_T1"`

### 3.2 UnitSkinTable.json 업데이트

```json
{
  "unit_visuals": [
    {
      "unit_id": 1001,
      "name": "해변의 궁수",
      "skins": [
        {
          "skin_id": "DEFAULT",
          "name": "기본",
          "is_default": true,
          "portrait_path": "Sprites/Portraits/1001_Default",
          "models": {
            "1": "Prefabs/Units/1001/Default_T1",
            "2": "Prefabs/Units/1001/Default_T2",
            "3": "Prefabs/Units/1001/Default_T3"
          },
          "projectile": "Prefabs/VFX/Arrow_Basic"
        }
      ]
    }
  ]
}
```

---

## 4. 체크리스트

### UnitPrefab 체크리스트

- [ ] UnitView 컴포넌트 추가
- [ ] UnitVisualController 컴포넌트 추가
- [ ] UnitCombatController 컴포넌트 추가 (비활성화)
- [ ] ModelContainer 하위 GameObject 생성
- [ ] ProjectileSpawnPoint 하위 GameObject 생성 (선택사항)
- [ ] SkillEffectPoint 하위 GameObject 생성 (선택사항)
- [ ] StarLevelText 하위 GameObject 생성 (선택사항)
- [ ] Prefab으로 저장
- [ ] FieldManager에 할당

### 등급별 모델 Prefab 체크리스트

- [ ] 3D 모델 Import 완료
- [ ] Animator 컴포넌트 추가
- [ ] Animator Controller 설정 (Idle, Attack, Skill, Dance)
- [ ] Animation Events 추가 (선택사항)
- [ ] ProjectileSpawnPoint 자식 추가 (선택사항)
- [ ] SkillEffectPoint 자식 추가 (선택사항)
- [ ] Prefab으로 저장
- [ ] Resources 폴더에 배치
- [ ] UnitSkinTable.json 경로 업데이트

---

## 5. 주의사항

1. **모델 Prefab은 순수 3D 모델만 포함**
   - UnitView, UnitVisualController 등의 컴포넌트는 포함하지 않음
   - UnitPrefab에만 포함

2. **Animator Controller는 모델 Prefab에 포함**
   - 각 등급별 모델마다 별도의 Animator Controller 사용 가능
   - 또는 공통 Animator Controller 공유

3. **투사체 발사 포인트 우선순위**
   - 모델의 ProjectileSpawnPoint (최우선)
   - UnitPrefab의 ProjectileSpawnPoint
   - 자동 생성된 기본 위치

4. **스케일 조정**
   - 등급별 스케일 (1.0, 1.2, 1.4)은 UnitPrefab 레벨에서 적용
   - 모델 Prefab의 스케일은 (1, 1, 1)로 유지

5. **Resources 폴더 사용**
   - `Resources.Load()`를 사용하므로 Prefab은 반드시 `Assets/Resources/` 하위에 있어야 함
   - 또는 Addressables 시스템으로 전환 가능 (추후 개선)

---

## 6. 트러블슈팅

### 문제: 모델이 로드되지 않음

**원인:**
- Resources 경로가 잘못됨
- Prefab이 Resources 폴더에 없음

**해결:**
- UnitSkinTable.json의 경로 확인
- Prefab이 `Assets/Resources/` 하위에 있는지 확인

### 문제: Animator가 작동하지 않음

**원인:**
- Animator Controller가 할당되지 않음
- Animation Events가 설정되지 않음

**해결:**
- 모델 Prefab의 Animator 컴포넌트 확인
- Animator Controller 할당 확인
- Animation Events 함수 이름 확인 (`OnAttackAnimationEvent`, `OnSkillAnimationEvent`)

### 문제: 투사체가 발사되지 않음

**원인:**
- ProjectileSpawnPoint를 찾을 수 없음
- 투사체 프리팹이 로드되지 않음

**해결:**
- 모델 또는 UnitPrefab에 ProjectileSpawnPoint가 있는지 확인
- UnitSkinTable.json의 projectile 경로 확인
- 투사체 프리팹이 Resources 폴더에 있는지 확인

