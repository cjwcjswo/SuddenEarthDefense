using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 유닛 스킨 데이터 테이블
    /// UnitSkinTable.json을 로드하고 조회하는 관리자
    /// </summary>
    public class UnitSkinDataTable
    {
        private Dictionary<int, UnitVisualData> _unitVisualMap = new Dictionary<int, UnitVisualData>();

        /// <summary>
        /// JSON에서 데이터 로드
        /// </summary>
        public void LoadFromJson(string json)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var root = JsonSerializer.Deserialize<UnitSkinDataTableRoot>(json, options);
            if (root == null || root.UnitVisuals == null)
            {
                return;
            }

            _unitVisualMap.Clear();
            foreach (var visualData in root.UnitVisuals)
            {
                _unitVisualMap[visualData.UnitID] = visualData;
            }
        }

        /// <summary>
        /// 유닛의 스킨 데이터 조회
        /// </summary>
        /// <param name="unitId">유닛 ID</param>
        /// <param name="skinId">스킨 ID (null이면 기본 스킨 반환)</param>
        /// <returns>스킨 데이터, 없으면 null</returns>
        public SkinData? GetSkinData(int unitId, string? skinId = null)
        {
            if (!_unitVisualMap.TryGetValue(unitId, out var visualData))
            {
                return null;
            }

            // 스킨 ID가 지정되지 않았거나 "DEFAULT"인 경우 기본 스킨 찾기
            if (string.IsNullOrEmpty(skinId) || skinId == "DEFAULT")
            {
                var defaultSkin = visualData.Skins.FirstOrDefault(s => s.IsDefault);
                if (defaultSkin != null)
                {
                    return defaultSkin;
                }
                // 기본 스킨이 없으면 첫 번째 스킨 반환
                return visualData.Skins.FirstOrDefault();
            }

            // 지정된 스킨 ID로 찾기
            return visualData.Skins.FirstOrDefault(s => s.SkinID == skinId);
        }

        /// <summary>
        /// 유닛의 모든 스킨 조회
        /// </summary>
        public List<SkinData> GetAllSkins(int unitId)
        {
            if (!_unitVisualMap.TryGetValue(unitId, out var visualData))
            {
                return new List<SkinData>();
            }

            return new List<SkinData>(visualData.Skins);
        }

        /// <summary>
        /// 유닛 비주얼 데이터 조회
        /// </summary>
        public UnitVisualData? GetUnitVisualData(int unitId)
        {
            _unitVisualMap.TryGetValue(unitId, out var visualData);
            return visualData;
        }

        /// <summary>
        /// 모든 유닛 비주얼 데이터 조회
        /// </summary>
        public IEnumerable<UnitVisualData> GetAllUnitVisualData()
        {
            return _unitVisualMap.Values;
        }
    }
}
