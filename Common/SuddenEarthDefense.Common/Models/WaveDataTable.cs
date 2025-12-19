using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// WaveTable JSON 로더 및 테이블 관리
    /// </summary>
    public class WaveDataTable
    {
        private readonly Dictionary<int, WaveData> _waveDataDict = new Dictionary<int, WaveData>();

        /// <summary>
        /// JSON 데이터로부터 WaveTable 로드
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

                // "waves" 배열 추출
                if (root.TryGetProperty("waves", out var wavesArray))
                {
                    var waveDataList = JsonSerializer.Deserialize<List<WaveData>>(wavesArray.GetRawText(), options);
                    if (waveDataList != null)
                    {
                        LoadFromList(waveDataList);
                    }
                }
                else
                {
                    // "waves" 키가 없으면 루트가 배열인 경우
                    var waveDataList = JsonSerializer.Deserialize<List<WaveData>>(jsonData, options);
                    if (waveDataList != null)
                    {
                        LoadFromList(waveDataList);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load WaveData from JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// WaveData 리스트로부터 테이블 초기화
        /// </summary>
        public void LoadFromList(List<WaveData> waveDataList)
        {
            _waveDataDict.Clear();
            foreach (var waveData in waveDataList)
            {
                _waveDataDict[waveData.WaveNumber] = waveData;
            }
        }

        /// <summary>
        /// 웨이브 번호로 WaveData 조회
        /// </summary>
        public WaveData? GetWaveData(int waveNumber)
        {
            return _waveDataDict.TryGetValue(waveNumber, out var data) ? data : null;
        }

        /// <summary>
        /// 모든 WaveData 조회
        /// </summary>
        public IEnumerable<WaveData> GetAllWaveData()
        {
            return _waveDataDict.Values.OrderBy(w => w.WaveNumber);
        }

        /// <summary>
        /// 보스 웨이브만 조회
        /// </summary>
        public IEnumerable<WaveData> GetBossWaves()
        {
            return _waveDataDict.Values.Where(w => w.IsBossWave).OrderBy(w => w.WaveNumber);
        }

        /// <summary>
        /// 최대 웨이브 번호 조회
        /// </summary>
        public int GetMaxWaveNumber()
        {
            return _waveDataDict.Keys.Count > 0 ? _waveDataDict.Keys.Max() : 0;
        }
    }
}

