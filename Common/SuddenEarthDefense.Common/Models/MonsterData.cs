using System.Text.Json.Serialization;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 몬스터 정적 데이터
    /// 게임 시작 시 로드되는 불변 데이터
    /// </summary>
    public class MonsterData
    {
        /// <summary>몬스터 고유 ID</summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>몬스터 이름</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>기본 체력</summary>
        [JsonPropertyName("base_hp")]
        public int BaseHp { get; set; }

        /// <summary>이동 속도 (초당 미터)</summary>
        [JsonPropertyName("speed")]
        public float Speed { get; set; }

        /// <summary>
        /// 방어력 (데미지 감쇄율, 0.0~1.0)
        /// [Deprecated] 새로운 코드는 BaseDef를 사용하세요.
        /// 하위 호환성을 위해 유지되며, 내부적으로 BaseDef / 100.0으로 변환됩니다.
        /// </summary>
        [System.Obsolete("Use BaseDef instead. This field is kept for backward compatibility.")]
        [JsonPropertyName("defense")]
        public float Defense
        {
            get => BaseDef / 100.0f;
            set => BaseDef = value * 100.0f;
        }

        #region 확장 스탯 (기획서 System_Stats.md 기반)

        /// <summary>기본 물리 방어력 (0~300 수치)</summary>
        [JsonPropertyName("base_def")]
        public float BaseDef { get; set; } = 0.0f;

        /// <summary>기본 마법 저항력 (0~300 수치)</summary>
        [JsonPropertyName("base_mr")]
        public float BaseMR { get; set; } = 0.0f;

        /// <summary>기본 강인함 (0.0~1.0, CC 지속 시간 감소율)</summary>
        [JsonPropertyName("base_tenacity")]
        public float BaseTenacity { get; set; } = 0.0f;

        #endregion

        /// <summary>처치 보상 골드</summary>
        [JsonPropertyName("gold_reward")]
        public int GoldReward { get; set; }

        /// <summary>프리팹 리소스 ID</summary>
        [JsonPropertyName("model_id")]
        public string ModelID { get; set; } = string.Empty;

        /// <summary>보스 몬스터 여부</summary>
        [JsonPropertyName("is_boss")]
        public bool IsBoss { get; set; }

        /// <summary>스폰 웨이브 번호 (보스의 경우)</summary>
        [JsonPropertyName("spawn_wave")]
        public int SpawnWave { get; set; }
    }
}

