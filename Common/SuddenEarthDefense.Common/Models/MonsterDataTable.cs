using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// MonsterTable JSON 로더 및 테이블 관리
    /// </summary>
    public class MonsterDataTable
    {
        private readonly Dictionary<int, MonsterData> _monsterDataDict = new Dictionary<int, MonsterData>();

        /// <summary>
        /// JSON 데이터로부터 MonsterTable 로드
        /// </summary>
        /// <param name="jsonData">JSON 문자열</param>
        public void LoadFromJson(string jsonData)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var jsonDoc = JsonDocument.Parse(jsonData);
                var root = jsonDoc.RootElement;

                // "monsters" 배열 추출
                if (root.TryGetProperty("monsters", out var monstersArray))
                {
                    var monsterDataList = JsonSerializer.Deserialize<List<MonsterData>>(monstersArray.GetRawText(), options);
                    if (monsterDataList != null)
                    {
                        LoadFromList(monsterDataList);
                    }
                }
                else
                {
                    // "monsters" 키가 없으면 루트가 배열인 경우
                    var monsterDataList = JsonSerializer.Deserialize<List<MonsterData>>(jsonData, options);
                    if (monsterDataList != null)
                    {
                        LoadFromList(monsterDataList);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load MonsterData from JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// MonsterData 리스트로부터 테이블 초기화
        /// </summary>
        public void LoadFromList(List<MonsterData> monsterDataList)
        {
            _monsterDataDict.Clear();
            foreach (var monsterData in monsterDataList)
            {
                _monsterDataDict[monsterData.Id] = monsterData;
            }
        }

        /// <summary>
        /// ID로 MonsterData 조회
        /// </summary>
        public MonsterData? GetMonsterData(int id)
        {
            return _monsterDataDict.TryGetValue(id, out var data) ? data : null;
        }

        /// <summary>
        /// 모든 MonsterData 조회
        /// </summary>
        public IEnumerable<MonsterData> GetAllMonsterData()
        {
            return _monsterDataDict.Values;
        }

        /// <summary>
        /// 보스 몬스터만 조회
        /// </summary>
        public IEnumerable<MonsterData> GetBossMonsters()
        {
            return _monsterDataDict.Values.Where(m => m.IsBoss);
        }

        /// <summary>
        /// 일반 몬스터만 조회
        /// </summary>
        public IEnumerable<MonsterData> GetNormalMonsters()
        {
            return _monsterDataDict.Values.Where(m => !m.IsBoss);
        }
    }
}

