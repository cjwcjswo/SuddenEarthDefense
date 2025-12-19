using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 판매 결과 모델
    /// </summary>
    public class SellResult
    {
        /// <summary>판매 성공 여부</summary>
        public bool Success { get; set; }

        /// <summary>환급 골드 금액</summary>
        public int RefundGold { get; set; }

        /// <summary>판매된 유닛 정보</summary>
        public UnitInstance? SoldUnit { get; set; }

        /// <summary>판매 실패 사유</summary>
        public string? FailureReason { get; set; }
    }
}

