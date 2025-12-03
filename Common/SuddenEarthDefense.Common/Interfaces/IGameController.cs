namespace SuddenEarthDefense.Common.Interfaces
{
    /// <summary>
    /// 게임 로직 추상화 인터페이스
    /// 싱글/멀티 모드가 동일한 방식으로 로직을 호출할 수 있도록 합니다.
    /// </summary>
    public interface IGameController
    {
        /// <summary>
        /// 게임 컨트롤러 초기화
        /// </summary>
        void Initialize();

        /// <summary>
        /// 게임 로직 업데이트
        /// </summary>
        /// <param name="deltaTime">경과 시간 (초)</param>
        void Update(float deltaTime);

        /// <summary>
        /// 유저 입력 처리
        /// </summary>
        /// <param name="input">입력 이벤트 (배치, 리롤 등)</param>
        void OnInput(object input); // TODO: InputEvent 타입 정의 필요

        /// <summary>
        /// 렌더링을 위한 상태 조회
        /// </summary>
        /// <returns>현재 게임 월드 상태</returns>
        object GetSnapshot(); // TODO: WorldState 타입 정의 필요
    }
}

