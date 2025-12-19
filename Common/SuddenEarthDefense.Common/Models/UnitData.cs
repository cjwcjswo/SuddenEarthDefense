using System.Text.Json.Serialization;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 유닛 정적 데이터 (UnitTable JSON 구조)
    /// 게임 시작 시 로드되는 불변 데이터
    /// </summary>
    public class UnitData
    {
        /// <summary>유닛 고유 ID</summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>유닛 이름</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>유닛 코스트 (상점 구매 가격)</summary>
        [JsonPropertyName("cost")]
        public int Cost { get; set; }

        /// <summary>기본 체력 (1성 기준)</summary>
        [JsonPropertyName("base_hp")]
        public int BaseHp { get; set; }

        /// <summary>기본 공격력 (1성 기준)</summary>
        [JsonPropertyName("base_ad")]
        public int BaseAd { get; set; }

        /// <summary>공격 속도 (초당 공격 횟수)</summary>
        [JsonPropertyName("attack_speed")]
        public float AttackSpeed { get; set; }

        /// <summary>공격 범위 (그리드 단위)</summary>
        [JsonPropertyName("attack_range")]
        public int AttackRange { get; set; }

        #region 확장 스탯 (기획서 System_Stats.md 기반)

        /// <summary>기본 주문력 (1.0 = 100%, 등급별 변화 없음)</summary>
        [JsonPropertyName("base_ap")]
        public float BaseAP { get; set; } = 100.0f;

        /// <summary>기본 치명타 확률 (0.25 = 25%, 등급별 변화 없음)</summary>
        [JsonPropertyName("base_crit_rate")]
        public float BaseCritRate { get; set; } = 0.25f;

        /// <summary>기본 치명타 배율 (1.5 = 150%, 등급별 변화 없음)</summary>
        [JsonPropertyName("base_crit_dmg")]
        public float BaseCritDmg { get; set; } = 1.5f;

        /// <summary>기본 피해 증폭 (0.0 = 0%, 등급별 변화 없음)</summary>
        [JsonPropertyName("base_dmg_amp")]
        public float BaseDmgAmp { get; set; } = 0.0f;

        /// <summary>기본 방어 관통 (0.0 = 0%, 등급별 변화 없음)</summary>
        [JsonPropertyName("base_penetration")]
        public float BasePenetration { get; set; } = 0.0f;

        /// <summary>기본 최대 마나 (등급별 변화 없음)</summary>
        [JsonPropertyName("base_max_mp")]
        public float BaseMaxMP { get; set; } = 60.0f;

        #endregion
    }
}

