using UnityEngine;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Game
{
    /// <summary>
    /// 몬스터 시각화 컴포넌트
    /// 몬스터 3D 모델 표시, HP 바, 보스 표시
    /// </summary>
    public class MonsterView : MonoBehaviour
    {
        [Header("Visual Settings")]
        [SerializeField] private GameObject _hpBarPrefab; // HP 바 프리팹 (선택사항)
        [SerializeField] private GameObject _bossIndicator; // 보스 표시 오브젝트 (선택사항)
        [SerializeField] private float _hpBarYOffset = 1.5f; // HP 바 Y 오프셋

        [Header("HP Bar Billboard")]
        [SerializeField] private bool _billboardHPBar = true; // HP 바가 카메라를 바라보도록 할지 여부
        [SerializeField] private Camera _targetCamera; // 타겟 카메라 (없으면 Main Camera 자동 사용)

        private MonsterInstance _monsterInstance;
        private GameObject _hpBarObject;
        private UnityEngine.UI.Slider _hpSlider;

        private void Awake()
        {
            // 카메라 자동 찾기
            if (_targetCamera == null)
            {
                _targetCamera = Camera.main;
                if (_targetCamera == null)
                {
                    _targetCamera = FindFirstObjectByType<Camera>();
                }
            }
        }

        /// <summary>
        /// 몬스터 인스턴스 초기화
        /// </summary>
        public void Initialize(MonsterInstance monster)
        {
            _monsterInstance = monster;
            UpdateVisuals();
        }

        /// <summary>
        /// 시각화 업데이트
        /// </summary>
        public void UpdateVisuals()
        {
            if (_monsterInstance == null) return;

            // 보스 표시 업데이트
            if (_bossIndicator != null)
            {
                _bossIndicator.SetActive(_monsterInstance.IsBoss);
            }

            // HP 바 업데이트
            UpdateHPBar();
        }

        /// <summary>
        /// HP 바 업데이트
        /// </summary>
        private void UpdateHPBar()
        {
            if (_monsterInstance == null) return;

            // HP 바가 없으면 생성
            if (_hpBarObject == null && _hpBarPrefab != null)
            {
                _hpBarObject = Instantiate(_hpBarPrefab, transform);
                _hpBarObject.transform.localPosition = Vector3.up * _hpBarYOffset;
                _hpSlider = _hpBarObject.GetComponentInChildren<UnityEngine.UI.Slider>();
            }

            // HP 바 값 업데이트
            if (_hpSlider != null)
            {
                float maxHP = _monsterInstance.Stats.MaxHP;
                float hpRatio = maxHP > 0 
                    ? _monsterInstance.CurrentHP / maxHP 
                    : 0f;
                _hpSlider.value = hpRatio;
            }
        }

        /// <summary>
        /// HP 바가 항상 카메라를 바라보도록 회전 조정 (Billboard 효과)
        /// Y Rotation은 0으로 고정하여 몬스터 회전과 무관하게 유지
        /// </summary>
        private void LateUpdate()
        {
            if (_billboardHPBar && _hpBarObject != null && _targetCamera != null)
            {
                // 카메라 방향 계산
                Vector3 directionToCamera = _targetCamera.transform.position - _hpBarObject.transform.position;
                
                if (directionToCamera != Vector3.zero)
                {
                    // 카메라를 바라보는 회전 계산
                    Quaternion lookRotation = Quaternion.LookRotation(-directionToCamera);
                    
                    // Y Rotation을 0으로 고정 (Euler 각도 사용)
                    Vector3 eulerAngles = lookRotation.eulerAngles;
                    eulerAngles.y = 0f; // Y Rotation을 0으로 고정
                    
                    // X, Z 회전만 적용 (Y는 항상 0)
                    _hpBarObject.transform.rotation = Quaternion.Euler(eulerAngles);
                }
            }
        }

        /// <summary>
        /// 몬스터 인스턴스 조회
        /// </summary>
        public MonsterInstance GetMonsterInstance()
        {
            return _monsterInstance;
        }

        private void OnDestroy()
        {
            if (_hpBarObject != null)
            {
                Destroy(_hpBarObject);
            }
        }
    }
}

