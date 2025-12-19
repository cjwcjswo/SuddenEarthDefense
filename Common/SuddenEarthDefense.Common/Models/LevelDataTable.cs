using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SuddenEarthDefense.Common.Models
{
    public class LevelData
    {
        [JsonPropertyName("level")]
        public int Level { get; set; }

        [JsonPropertyName("req_xp")]
        public int RequiredXp { get; set; }

        [JsonPropertyName("tier_rates")]
        public List<int> TierRates { get; set; } = new List<int>();
    }

    public class LevelDataTable
    {
        private Dictionary<int, LevelData> _levelDataMap = new Dictionary<int, LevelData>();

        public void LoadFromJson(string jsonContent)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };

                var levelList = JsonSerializer.Deserialize<List<LevelData>>(jsonContent, options);
                if (levelList != null)
                {
                    _levelDataMap = levelList.ToDictionary(l => l.Level, l => l);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Failed to load LevelData: {ex.Message}");
            }
        }

        public LevelData? GetLevelData(int level)
        {
            if (_levelDataMap.TryGetValue(level, out var data))
            {
                return data;
            }
            return null;
        }

        public int GetRequiredXp(int level)
        {
            var data = GetLevelData(level);
            return data != null ? data.RequiredXp : 0;
        }

        public List<int> GetTierRates(int level)
        {
            var data = GetLevelData(level);
            // 데이터가 없으면 기본값 반환 (혹은 빈 리스트)
            return data != null ? data.TierRates : new List<int> { 100, 0, 0, 0, 0 };
        }
    }
}

