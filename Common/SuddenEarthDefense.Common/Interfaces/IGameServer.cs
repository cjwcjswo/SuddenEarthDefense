using System;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.Interfaces
{
    /// <summary>
    /// 게임 서버 인터페이스
    /// 싱글/멀티 모드 공통 인터페이스로, ServerSimulator와 실제 서버가 모두 구현
    /// </summary>
    public interface IGameServer
    {
        /// <summary>
        /// 서버 → 클라이언트 이벤트 (구독)
        /// </summary>
        event Action<IGameEvent> OnGameEvent;

        /// <summary>
        /// 유닛 배치 요청 (클라이언트 → 서버)
        /// </summary>
        /// <param name="unitInstanceId">유닛 인스턴스 ID</param>
        /// <param name="gridIndex">배치할 그리드 인덱스 (0~23)</param>
        void RequestPlaceUnit(long unitInstanceId, int gridIndex);

        /// <summary>
        /// 유닛 제거 요청 (클라이언트 → 서버)
        /// </summary>
        /// <param name="unitInstanceId">유닛 인스턴스 ID</param>
        void RequestRemoveUnit(long unitInstanceId);

        /// <summary>
        /// 몬스터 스폰 요청 (클라이언트 → 서버, 테스트용)
        /// </summary>
        void RequestSpawnMonster();

        // 상점 시스템
        /// <summary>
        /// 유닛 구매 요청 (클라이언트 → 서버)
        /// </summary>
        /// <param name="slotIndex">상점 슬롯 인덱스 (0~4)</param>
        void RequestBuyUnit(int slotIndex);

        /// <summary>
        /// 상점 리롤 요청 (클라이언트 → 서버)
        /// </summary>
        void RequestReroll();

        /// <summary>
        /// 경험치 구매 요청 (클라이언트 → 서버)
        /// </summary>
        void RequestBuyXP();

        /// <summary>
        /// 상점 잠금 토글 요청 (클라이언트 → 서버)
        /// </summary>
        void RequestToggleLock();

        // 유닛 관리
        /// <summary>
        /// 유닛 판매 요청 (클라이언트 → 서버)
        /// </summary>
        /// <param name="unitInstanceId">판매할 유닛 인스턴스 ID</param>
        void RequestSellUnit(long unitInstanceId);

        /// <summary>
        /// 유닛을 대기석으로 이동 요청 (클라이언트 → 서버)
        /// </summary>
        /// <param name="unitInstanceId">이동할 유닛 인스턴스 ID</param>
        /// <param name="benchIndex">대기석 인덱스 (0~8)</param>
        void RequestMoveUnitToBench(long unitInstanceId, int benchIndex);

        /// <summary>
        /// 유닛을 필드에서 대기석으로 복귀 요청 (클라이언트 → 서버)
        /// </summary>
        /// <param name="unitInstanceId">복귀할 유닛 인스턴스 ID</param>
        void RequestRecallUnit(long unitInstanceId);
    }
}

