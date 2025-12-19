using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 웨이브 데이터
    /// 각 웨이브의 스폰 정보를 정의
    /// </summary>
    public class WaveData
    {
        /// <summary>웨이브 번호</summary>
        [JsonPropertyName("wave_number")]
        public int WaveNumber { get; set; }

        /// <summary>스폰 간격 (초)</summary>
        [JsonPropertyName("spawn_interval")]
        public float SpawnInterval { get; set; }

        /// <summary>스폰될 몬스터 데이터 ID 목록</summary>
        [JsonPropertyName("monster_data_ids")]
        public List<int> MonsterDataIDs { get; set; } = new List<int>();

        /// <summary>각 몬스터 타입별 스폰 개수 (MonsterDataIDs와 1:1 매핑)</summary>
        [JsonPropertyName("spawn_counts")]
        public List<int> SpawnCounts { get; set; } = new List<int>();

        /// <summary>보스 웨이브 여부</summary>
        [JsonPropertyName("is_boss_wave")]
        public bool IsBossWave { get; set; }

        /// <summary>
        /// 총 스폰될 몬스터 수 계산
        /// </summary>
        public int GetTotalSpawnCount()
        {
            int total = 0;
            for (int i = 0; i < SpawnCounts.Count; i++)
            {
                total += SpawnCounts[i];
            }
            return total;
        }
    }
}

