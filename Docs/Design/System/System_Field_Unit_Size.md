# [System] 필드 규격 및 유닛 판정 시스템 (Field & Unit Specs)

## 1. 개요 (Overview)

본 문서는 게임 내 물리적 공간(Field)의 생성 규칙과, 그 위에서 작동하는 유닛의 크기 및 사거리 판정 로직을 정의한다.
핵심 원칙은 **"비주얼(Visual)과 로직(Logic)의 분리"**이다. 유닛이 성장을 통해 외형이 아무리 커지더라도, 논리적으로는 항상 **단 하나의 그리드 셀(1 Cell)**만을 점유한다.

---

## 2. 그리드 및 메트릭 표준 (Grid & Metric Standards)

유니티(Unity) 월드 좌표계(Unit)를 기준으로 한 물리적 수치 정의이다.

### 2.1 셀 규격 (Cell Specification)

* **1 Cell Size:** **`2.0` Unity Unit (2.0m)**
* *선정 근거:* 일반적인 인간형 캐릭터(약 1m 지름)가 3성으로 성장하여 1.5배 커져도(1.5m), 옆 타일 유닛과 겹치지 않는 여유 공간(Padding)을 확보하기 위함.


* **Grid Center:** 각 타일의 중심점(Pivot)을 유닛의 위치로 간주한다.

### 2.2 맵 구조 (Map Structure)

* **필드 (Field):** 4행 6열 (직사각형)
* **대기석 (Bench):** 1행 9열 (직사각형 / 선형)
* **배치 간격:** 모든 셀은 `2.0` 간격으로 정렬된다.

---

## 3. 맵 생성 로직 (Map Generation Logic)

### 3.1 동적 생성 프로세스 (Dynamic Instantiation)

게임 시작 시 `MapGenerator` 스크립트가 프리팹을 로드하고 논리적 데이터를 주입한다.

1. **아일랜드 배치:** 플레이어(`PlayerIndex`)마다 `Offset (200, 0, 0)` 간격으로 맵 프리팹 생성.
2. **앵커(Anchor) 탐색:** 프리팹 내부의 `FieldOrigin`, `BenchOrigin` 트랜스폼 찾기.
3. **그리드 데이터 생성:**

```csharp
// [가상 코드] 맵 생성 루프
// CELL_SIZE = 2.0f
for (int row = 0; row < 4; row++) {
    for (int col = 0; col < 6; col++) {
        // 1. 월드 좌표 계산 (직사각형 공식)
        float x = col * CELL_SIZE;
        float z = row * CELL_SIZE;
        Vector3 spawnPos = FieldOrigin.position + new Vector3(x, 0, z);

        // 2. 논리 객체(Tile) 생성 및 매핑
        CreateTileAt(spawnPos, row, col);
        
        // 3. (디버깅) Scene 뷰에서 확인하기 위한 큐브 생성 (투명)
    }
}

```

### 3.2 대기석 생성

* `BenchOrigin`을 기준으로 `CELL_SIZE` 간격으로 9개를 가로로 나열.
* 대기석의 논리적 좌표는 `Row: -1`, `Col: 0~8`로 관리하거나 별도의 배열 사용.

---

## 4. 유닛 점유 및 크기 판정 (Occupancy & Size)

### 4.1 점유 규칙 (Occupancy Rule)

* **1 Unit = 1 Tile:** 모든 유닛은 크기에 상관없이 오직 **자신이 배치된 타일 1개**만 `Occupied` 상태로 만든다.
* **충돌 처리:**
* **Logic:** 이동이나 배치 시, 타일의 `CurrentUnit` 변수만 확인하면 된다. 주변 타일을 검사할 필요가 없다.
* **Visual:** 유닛 모델에는 `CapsuleCollider`를 적용하여, 유닛끼리 겹쳤을 때 물리 엔진이 자연스럽게 밀어내도록 설정한다. (단, 로직 좌표는 변하지 않음)



### 4.2 비주얼 스케일링 (Visual Scaling)

유닛 등급(Star Level)에 따른 모델 크기 변화표.

| 등급 | 스케일 계수 | 모델 크기 (예시) | 셀 점유율 (2.0m 기준) | 비고 |
| --- | --- | --- | --- | --- |
| **1성** | **1.0x** | 1.0m | 50% | 넉넉함 |
| **2성** | **1.2x** | 1.2m | 60% | 적당함 |
| **3성** | **1.4x** | 1.4m | 70% | 꽉 차 보임 (위압감) |

> **구현:** `UnitView.cs`에서 `transform.localScale = Vector3.one * scaleFactor` 적용.

---

## 5. 사거리 계산 로직 (Range Calculation)

육각형 그리드가 아닌 **직사각형 그리드**에서의 거리 계산 방식 정의.

### 5.1 거리 측정 공식 (Distance Formula)

TFT나 체스류 게임에서 주로 사용하는 **유클리드 거리(Euclidean Distance)** 혹은 **체비쇼프 거리(Chebyshev Distance)** 중, 본 프로젝트는 직관적인 **'타일 칸 수'** 개념인 체비쇼프 방식을 변형하여 사용하거나, 단순하게 **원형 반경(Radius)** 방식을 사용한다.

**[채택] 유클리드 거리 (원형 범위)**
가장 자연스러운 전투 양상을 위해, 실제 월드 좌표 거리를 기준으로 판정한다.

* **공식:** Distance = \sqrt{(Target.x - Self.x)^2 + (Target.z - Self.z)^2}
* **판정:** `Distance <= (AttackRange * CELL_SIZE)`

### 5.2 사거리 데이터 (Attack Range Data)

| 직업군 | 사거리 수치 (Grid) | 실제 월드 반경 (m) | 설명 |
| --- | --- | --- | --- |
| **근접 (Melee)** | **1** | **약 2.5m** | 바로 옆 및 대각선 인접 타일 공격 가능 |
| **중거리 (Mid)** | **2** | **4.0m** | 2칸 떨어진 적까지 공격 |
| **원거리 (Long)** | **4** | **8.0m** | 맵의 절반 이상 커버 (저격수 등) |
| **글로벌 (Global)** | **99** | **Unlimited** | 맵 전체 (특수 스킬) |

> *참고: 근접 사거리(1)를 2.0m가 아닌 2.5m로 잡는 이유는, 대각선에 있는 적(\sqrt{2^2+2^2} \approx 2.82)이나 미세한 위치 오차를 커버하여 헛손질을 방지하기 위함이다.*

### 5.3 타겟 서칭 알고리즘 (Targeting)

1. **가장 가까운 적:**
* `MapController`에 등록된 모든 적 유닛 리스트를 순회.
* `(내 위치 - 적 위치).sqrMagnitude` (거리 제곱)이 가장 작은 유닛을 타겟으로 선정.


2. **사거리 내 적:**
* 타겟과의 거리가 `AttackRange * CELL_SIZE` 보다 작거나 같으면 공격 시작.
* 멀다면 이동(Move) 로직 수행.



---

## 6. 개발 데이터 구조 (Technical Spec)

### 6.1 GridUtils 클래스 (Shared.Logic)

서버와 클라이언트가 공용으로 사용하는 수학 라이브러리.

```csharp
public static class GridConfig
{
    public const float CELL_SIZE = 2.0f;
}

public static class GridUtils
{
    // 그리드 좌표 -> 월드 좌표
    public static Vector3 GetPos(int r, int c, Vector3 origin) {
        return origin + new Vector3(c * GridConfig.CELL_SIZE, 0, r * GridConfig.CELL_SIZE);
    }

    // 사거리 판정 (성능을 위해 제곱근 없는 sqrMagnitude 사용 권장)
    public static bool IsInAttackRange(Unit attacker, Unit target) {
        float distanceSqr = (attacker.Position - target.Position).sqrMagnitude;
        float rangeReal = attacker.Stat.AttackRange * GridConfig.CELL_SIZE;
        
        // 근접(1칸)일 경우 대각선 등을 고려하여 약간의 보정값(+0.5 tile) 추가 권장
        if(attacker.Stat.AttackRange == 1) rangeReal += (GridConfig.CELL_SIZE * 0.5f);

        return distanceSqr <= (rangeReal * rangeReal);
    }
}

```

---

### 📝 개발 체크리스트

1. **MapGenerator:** `CELL_SIZE = 2.0` 상수를 적용하여 타일 생성 간격 조정.
2. **Visual:** 유닛 모델 스케일을 1/2/3성별로 조정해보고, `2.0` 그리드 안에서 겹치지 않는지 시각적 테스트.
3. **Range:** 유닛 2개를 배치하고 거리에 따라 `IsInAttackRange` 함수가 `true/false`를 정확히 반환하는지 로그 출력 테스트.
4. **Collider:** 유닛의 `CapsuleCollider` 반지름을 0.4~0.5m 정도로 설정 (지름 0.8~1.0m).