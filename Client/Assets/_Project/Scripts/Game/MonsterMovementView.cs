using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Game
{
    /// <summary>
    /// 몬스터 이동 시각화 컴포넌트
    /// 서버 좌표 수신 시 보간 (멀티플레이) 또는 직접 이동 로직 호출 (싱글 모드)
    /// </summary>
    public class MonsterMovementView : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _interpolationSpeed = 10f; // 보간 속도 (멀티플레이용)
        [SerializeField] private bool _useInterpolation = true; // 보간 사용 여부

        private MonsterInstance _monsterInstance;
        private MonsterView _monsterView;
        private (float x, float z)[] _waypoints;
        private Vector3 _targetPosition; // 목표 위치 (서버에서 받은 위치 또는 계산된 위치)
        private bool _isSinglePlayer = true; // 싱글 모드 여부

        /// <summary>
        /// 초기화
        /// </summary>
        public void Initialize(MonsterInstance monster, bool isSinglePlayer = true)
        {
            _monsterInstance = monster;
            _isSinglePlayer = isSinglePlayer;
            _monsterView = GetComponent<MonsterView>();
            
            // 웨이포인트 로드
            _waypoints = TrackUtils.GetAllWaypoints();

            // 초기 위치 설정
            if (_monsterInstance != null)
            {
                var pos = _monsterInstance.GetPosition();
                transform.position = new Vector3(pos.x, 0, pos.z);
                _targetPosition = transform.position;
            }
        }

        private void Update()
        {
            if (_monsterInstance == null || _waypoints == null) return;

            // 서버 틱 사이를 부드럽게 보간 (싱글/멀티 모드 공통)
            // 서버는 0.1초마다 위치를 업데이트하고, 클라는 그 사이를 보간
            if (_useInterpolation)
            {
                // 선형 보간
                transform.position = Vector3.Lerp(
                    transform.position, 
                    _targetPosition, 
                    Time.deltaTime * _interpolationSpeed
                );
            }
            else
            {
                // 즉시 이동 (디버깅용)
                transform.position = _targetPosition;
            }

            // 방향 회전 (다음 웨이포인트를 바라보기)
            UpdateRotation();
        }

        /// <summary>
        /// 회전 업데이트 (다음 웨이포인트 방향)
        /// </summary>
        private void UpdateRotation()
        {
            if (_waypoints == null || _monsterInstance == null) return;

            int nextWpIndex = _monsterInstance.CurrentWaypointIndex;
            if (nextWpIndex < _waypoints.Length)
            {
                var targetWp = _waypoints[nextWpIndex];
                Vector3 targetPos = new Vector3(targetWp.x, transform.position.y, targetWp.z);
                Vector3 direction = (targetPos - transform.position).normalized;
                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }
            }
        }

        /// <summary>
        /// 서버 좌표 업데이트 (멀티플레이용)
        /// </summary>
        public void UpdateServerPosition(float x, float z, int waypointIndex)
        {
            _targetPosition = new Vector3(x, 0, z);
            if (_monsterInstance != null)
            {
                _monsterInstance.SetPosition(x, z);
                _monsterInstance.CurrentWaypointIndex = waypointIndex;
            }
        }

        /// <summary>
        /// 몬스터 인스턴스 조회
        /// </summary>
        public MonsterInstance GetMonsterInstance()
        {
            return _monsterInstance;
        }
    }
}

