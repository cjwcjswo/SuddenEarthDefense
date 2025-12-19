namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 런타임 몬스터 인스턴스
    /// 인게임에서 생성되어 관리되는 몬스터 객체 정보
    /// </summary>
    public class MonsterInstance
    {
        private static long _nextInstanceId = 1;

        /// <summary>객체 고유 식별자</summary>
        public long InstanceID { get; private set; }

        /// <summary>MonsterTable 참조 ID</summary>
        public int DataID { get; set; }

        /// <summary>현재 HP</summary>
        public float CurrentHP { get; set; }

        /// <summary>
        /// 최대 HP
        /// [레거시] 하위 호환성을 위해 유지됩니다. 새로운 코드는 Stats.MaxHP를 사용하세요.
        /// </summary>
        [System.Obsolete("Use Stats.MaxHP instead. This property is kept for backward compatibility.")]
        public float MaxHP
        {
            get => Stats.MaxHP;
            set
            {
                var stats = Stats;
                stats.MaxHP = value;
                Stats = stats;
            }
        }

        /// <summary>전체 스탯 구조체</summary>
        public MonsterStat Stats { get; set; }

        /// <summary>현재 목표 웨이포인트 인덱스 (0~3)</summary>
        public int CurrentWaypointIndex { get; set; } = 1; // 스폰 시 WP 0에서 시작하여 WP 1로 향함

        /// <summary>현재 위치 X 좌표</summary>
        public float PositionX { get; set; }

        /// <summary>현재 위치 Z 좌표</summary>
        public float PositionZ { get; set; }

        /// <summary>보스 몬스터 여부</summary>
        public bool IsBoss { get; set; }

        /// <summary>완주한 바퀴 수 (보스의 경우 1바퀴 완주 후 Despawn)</summary>
        public int LapCount { get; set; } = 0;

        /// <summary>
        /// MonsterInstance 생성자
        /// </summary>
        public MonsterInstance()
        {
            InstanceID = _nextInstanceId++;
        }

        /// <summary>
        /// MonsterInstance 생성자 (복사용)
        /// </summary>
        public MonsterInstance(MonsterInstance other)
        {
            InstanceID = _nextInstanceId++;
            DataID = other.DataID;
            CurrentHP = other.CurrentHP;
            Stats = other.Stats;
            CurrentWaypointIndex = other.CurrentWaypointIndex;
            PositionX = other.PositionX;
            PositionZ = other.PositionZ;
            IsBoss = other.IsBoss;
            LapCount = other.LapCount;
        }

        /// <summary>
        /// HP를 최대치로 회복
        /// </summary>
        public void RestoreHP()
        {
            CurrentHP = Stats.MaxHP;
        }

        /// <summary>
        /// 현재 위치를 튜플로 반환
        /// </summary>
        public (float x, float z) GetPosition()
        {
            return (PositionX, PositionZ);
        }

        /// <summary>
        /// 위치 설정
        /// </summary>
        public void SetPosition(float x, float z)
        {
            PositionX = x;
            PositionZ = z;
        }

        /// <summary>
        /// 데미지 적용 (레거시 메서드, 하위 호환성 유지)
        /// </summary>
        /// <param name="damage">기본 데미지</param>
        /// <param name="defense">방어력 (0.0~1.0, 레거시 형식)</param>
        /// <returns>실제 적용된 데미지</returns>
        [System.Obsolete("Use TakeDamage(UnitStat, MonsterStat, bool, float, float, Random) instead.")]
        public float TakeDamage(float damage, float defense)
        {
            // 레거시 방어력 공식 사용 (1 - defense)
            float finalDamage = damage * (1.0f - defense);
            
            // HP 감소
            CurrentHP -= finalDamage;
            if (CurrentHP < 0)
            {
                CurrentHP = 0;
            }

            return finalDamage;
        }

        /// <summary>
        /// 데미지 적용 (새로운 전투 공식 사용)
        /// </summary>
        /// <param name="damage">계산된 최종 데미지</param>
        /// <returns>실제 적용된 데미지</returns>
        public float TakeDamage(float damage)
        {
            // HP 감소
            CurrentHP -= damage;
            if (CurrentHP < 0)
            {
                CurrentHP = 0;
            }

            return damage;
        }

        /// <summary>
        /// 사망 여부 확인
        /// </summary>
        public bool IsDead()
        {
            return CurrentHP <= 0;
        }
    }
}

