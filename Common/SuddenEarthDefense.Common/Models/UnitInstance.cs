using System.Collections.Generic;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 런타임 유닛 인스턴스
    /// 인게임에서 생성되어 관리되는 객체 정보
    /// </summary>
    public class UnitInstance
    {
        private static long _nextInstanceId = 1;

        /// <summary>객체 고유 식별자</summary>
        public long InstanceID { get; private set; }

        /// <summary>UnitTable 참조 ID</summary>
        public int DataID { get; set; }

        /// <summary>현재 등급 (1~3)</summary>
        public int StarLevel { get; set; } = 1;

        /// <summary>소유 플레이어 ID</summary>
        public int OwnerPlayerID { get; set; }

        /// <summary>위치 인덱스 (-1이면 대기석, 0~23은 필드)</summary>
        public int GridIndex { get; set; } = -1;

        /// <summary>대기석 인덱스 (0~8, -1은 미배치)</summary>
        public int BenchIndex { get; set; } = -1;

        /// <summary>현재 HP</summary>
        public float CurrentHp { get; set; }

        /// <summary>최대 HP (등급에 따라 계산됨)</summary>
        public float MaxHp { get; set; }

        /// <summary>
        /// 공격력 (등급에 따라 계산됨)
        /// [레거시] 하위 호환성을 위해 유지됩니다. 새로운 코드는 Stats.AD를 사용하세요.
        /// </summary>
        [System.Obsolete("Use Stats.AD instead. This property is kept for backward compatibility.")]
        public float AttackDamage
        {
            get => Stats.AD;
            set
            {
                var stats = Stats;
                stats.AD = value;
                Stats = stats;
            }
        }

        /// <summary>전체 스탯 구조체</summary>
        public UnitStat Stats { get; set; }

        /// <summary>현재 마나</summary>
        public float CurrentMP { get; set; } = 0.0f;

        /// <summary>아이템 리스트 (추후 확장용)</summary>
        public List<int> Items { get; set; } = new List<int>();

        /// <summary>
        /// UnitInstance 생성자
        /// </summary>
        public UnitInstance()
        {
            InstanceID = _nextInstanceId++;
        }

        /// <summary>
        /// UnitInstance 생성자 (복사용)
        /// </summary>
        public UnitInstance(UnitInstance other)
        {
            InstanceID = _nextInstanceId++;
            DataID = other.DataID;
            StarLevel = other.StarLevel;
            OwnerPlayerID = other.OwnerPlayerID;
            GridIndex = other.GridIndex;
            BenchIndex = other.BenchIndex;
            CurrentHp = other.CurrentHp;
            MaxHp = other.MaxHp;
            Stats = other.Stats;
            CurrentMP = other.CurrentMP;
            Items = new List<int>(other.Items);
        }

        /// <summary>
        /// HP를 최대치로 회복
        /// </summary>
        public void RestoreHp()
        {
            CurrentHp = MaxHp;
        }

        /// <summary>
        /// 필드에 배치되어 있는지 확인
        /// </summary>
        public bool IsOnField()
        {
            return GridIndex >= 0 && GridIndex < RectGridUtils.TotalTiles;
        }

        /// <summary>
        /// 대기석에 있는지 확인
        /// </summary>
        public bool IsOnBench()
        {
            return GridIndex == -1 && BenchIndex >= 0 && BenchIndex < 9;
        }

        #region 마나 시스템

        /// <summary>
        /// 마나 충전
        /// </summary>
        /// <param name="amount">충전량</param>
        public void ChargeMana(float amount)
        {
            CurrentMP += amount;
            // 최대 마나를 초과하지 않도록 제한 (초과분은 삭제되지만, 스킬 사용 전까지는 유지)
            if (CurrentMP > Stats.MaxMP)
            {
                CurrentMP = Stats.MaxMP;
            }
        }

        /// <summary>
        /// 스킬 사용 가능 여부 확인
        /// </summary>
        public bool CanCastSkill()
        {
            return CurrentMP >= Stats.MaxMP;
        }

        /// <summary>
        /// 스킬 사용 시 마나 소모 (0으로 리셋)
        /// 초과분 삭제: 58/60에서 평타(+10)를 쳐서 68이 되어도, 스킬 사용 후엔 0이 됨
        /// </summary>
        public void ConsumeMana()
        {
            CurrentMP = 0.0f;
        }

        /// <summary>
        /// 라운드 시작 시 마나 초기화
        /// </summary>
        public void ResetMana()
        {
            CurrentMP = SuddenEarthDefense.Common.GameLogic.GameConstants.StartingMP;
        }

        #endregion
    }
}

