using System.Collections.Generic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 게임 상태 스냅샷
    /// 서버 → 클라이언트 전송용 게임 상태 데이터
    /// </summary>
    public class GameState
    {
        /// <summary>필드 유닛 목록</summary>
        public List<UnitInstance> FieldUnits { get; set; } = new List<UnitInstance>();

        /// <summary>대기석 유닛 목록</summary>
        public List<UnitInstance> BenchUnits { get; set; } = new List<UnitInstance>();

        /// <summary>활성 몬스터 목록</summary>
        public List<MonsterInstance> ActiveMonsters { get; set; } = new List<MonsterInstance>();

        /// <summary>현재 골드</summary>
        public int Gold { get; set; }

        /// <summary>현재 레벨</summary>
        public int Level { get; set; }

        /// <summary>현재 경험치</summary>
        public int Experience { get; set; }

        /// <summary>현재 웨이브 번호</summary>
        public int CurrentWave { get; set; }

        /// <summary>웨이브 진행 중 여부</summary>
        public bool IsWaveActive { get; set; }
    }
}

