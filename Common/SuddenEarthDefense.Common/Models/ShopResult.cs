using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 상점 작업 결과 (구매, 리롤 등)
    /// </summary>
    public class ShopResult
    {
        /// <summary>작업 성공 여부</summary>
        public bool Success { get; set; }

        /// <summary>실패 사유 (실패 시)</summary>
        public string? FailureReason { get; set; }

        /// <summary>생성된 유닛 인스턴스 (구매 성공 시)</summary>
        public UnitInstance? PurchasedUnit { get; set; }

        /// <summary>소모된 골드</summary>
        public int GoldSpent { get; set; }

        /// <summary>획득한 경험치 (XP 구매 시)</summary>
        public int ExperienceGained { get; set; }
    }
}

