using System.Collections.Generic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 합성 결과 모델
    /// </summary>
    public class MergeResult
    {
        /// <summary>합성 성공 여부</summary>
        public bool Success { get; set; }

        /// <summary>업그레이드된 유닛 (성공 시)</summary>
        public UnitInstance? UpgradedUnit { get; set; }

        /// <summary>제거된 유닛 리스트 (Victims)</summary>
        public List<UnitInstance> RemovedUnits { get; set; } = new List<UnitInstance>();

        /// <summary>합성 실패 사유</summary>
        public string? FailureReason { get; set; }
    }
}

