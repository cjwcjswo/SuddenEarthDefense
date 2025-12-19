using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 유닛 스킨 데이터
    /// 스킨별 모델 경로, 초상화 경로, 투사체 경로를 정의합니다.
    /// </summary>
    public class SkinData
    {
        [JsonPropertyName("skin_id")]
        public string SkinID { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("is_default")]
        public bool IsDefault { get; set; }

        [JsonPropertyName("portrait_path")]
        public string PortraitPath { get; set; } = string.Empty;

        /// <summary>
        /// 등급별 모델 경로 (1, 2, 3성)
        /// Key: "1", "2", "3" (문자열)
        /// Value: 프리팹 경로
        /// </summary>
        [JsonPropertyName("models")]
        public Dictionary<string, string> Models { get; set; } = new Dictionary<string, string>();

        [JsonPropertyName("projectile")]
        public string Projectile { get; set; } = string.Empty;
    }

    /// <summary>
    /// 유닛 비주얼 데이터
    /// 유닛 ID와 해당 유닛의 모든 스킨 정보를 포함합니다.
    /// </summary>
    public class UnitVisualData
    {
        [JsonPropertyName("unit_id")]
        public int UnitID { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("skins")]
        public List<SkinData> Skins { get; set; } = new List<SkinData>();
    }

    /// <summary>
    /// 유닛 스킨 데이터 테이블 루트 구조
    /// </summary>
    public class UnitSkinDataTableRoot
    {
        [JsonPropertyName("unit_visuals")]
        public List<UnitVisualData> UnitVisuals { get; set; } = new List<UnitVisualData>();
    }
}
