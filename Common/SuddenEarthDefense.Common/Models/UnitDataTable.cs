using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// UnitTable JSON 로더 및 테이블 관리
    /// </summary>
    public class UnitDataTable
    {
        private readonly Dictionary<int, UnitData> _unitDataDict = new Dictionary<int, UnitData>();

        /// <summary>
        /// JSON 데이터로부터 UnitTable 로드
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

                var unitDataList = JsonSerializer.Deserialize<List<UnitData>>(jsonData, options);
                if (unitDataList != null)
                {
                    LoadFromList(unitDataList);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load UnitData from JSON: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// UnitData 리스트로부터 테이블 초기화
        /// </summary>
        public void LoadFromList(List<UnitData> unitDataList)
        {
            _unitDataDict.Clear();
            foreach (var unitData in unitDataList)
            {
                _unitDataDict[unitData.Id] = unitData;
            }
        }

        /// <summary>
        /// ID로 UnitData 조회
        /// </summary>
        public UnitData? GetUnitData(int id)
        {
            return _unitDataDict.TryGetValue(id, out var data) ? data : null;
        }

        /// <summary>
        /// 모든 UnitData 조회
        /// </summary>
        public IEnumerable<UnitData> GetAllUnitData()
        {
            return _unitDataDict.Values;
        }

        /// <summary>
        /// 코스트로 UnitData 조회
        /// </summary>
        public IEnumerable<UnitData> GetUnitDataByCost(int cost)
        {
            return _unitDataDict.Values.Where(u => u.Cost == cost);
        }
    }
}

