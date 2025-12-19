using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Game
{
    /// <summary>
    /// 유닛 전투 컨트롤러 (시각화 전용)
    /// 서버에서 발행된 전투 이벤트를 받아 애니메이션, 투사체, 이펙트를 표시합니다.
    /// 전투 로직은 서버(CombatManager)에서 처리됩니다.
    /// </summary>
    public class UnitCombatController : MonoBehaviour
    {
        private UnitInstance _unitInstance;
        private UnitView _unitView;
        private UnitVisualController _visualController;
        private Vector3 _unitPosition;

        [Header("Projectile Settings")]
        [SerializeField] private float _projectileSpeed = 10f; // 투사체 속도
        [SerializeField] private float _projectileLifetime = 5f; // 투사체 생존 시간

        private void Awake()
        {
            _unitView = GetComponent<UnitView>();
            _visualController = GetComponent<UnitVisualController>();
        }

        /// <summary>
        /// 초기화
        /// </summary>
        public void Initialize(UnitInstance unit)
        {
            _unitInstance = unit;
            UpdateUnitPosition();
        }

        private void Update()
        {
            if (_unitInstance == null) return;

            // 유닛이 필드에 배치되어 있지 않으면 업데이트 안 함
            if (!_unitInstance.IsOnField())
            {
                return;
            }

            // 위치 업데이트 (시각화용)
            UpdateUnitPosition();
        }

        private void UpdateUnitPosition()
        {
            // FieldManager에서 유닛의 월드 위치 가져오기
            var fieldManager = FindFirstObjectByType<FieldManager>();
            if (fieldManager != null)
            {
                var tile = fieldManager.GetTile(_unitInstance.GridIndex);
                if (tile != null)
                {
                    _unitPosition = tile.transform.position;
                }
            }
        }

        /// <summary>
        /// 타겟 위치를 향해 회전 (시각화용)
        /// </summary>
        public void LookAtTargetPosition(Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - _unitPosition).normalized;

            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        /// <summary>
        /// 공격 애니메이션 이벤트 (Animation Event에서 호출)
        /// 모델의 Animator Controller에서 "OnAttackEvent"로 호출
        /// </summary>
        public void OnAttackAnimationEvent()
        {
            // 서버에서 이미 데미지가 적용되었으므로, 여기서는 투사체 시각화만 수행
            // 타겟 정보는 서버 이벤트에서 받아와야 하지만, 현재는 Animation Event에서 직접 호출되므로
            // 투사체 발사는 서버 이벤트 기반으로 처리하는 것이 좋습니다.
            // 이 메서드는 레거시 호환성을 위해 유지합니다.
        }

        /// <summary>
        /// 스킬 애니메이션 이벤트 (Animation Event에서 호출)
        /// 모델의 Animator Controller에서 "OnSkillEvent"로 호출
        /// </summary>
        public void OnSkillAnimationEvent()
        {
            // 스킬 이펙트 생성 (시각화만)
            SpawnSkillEffect();
        }

        /// <summary>
        /// 투사체 발사 (시각화 전용)
        /// 서버 이벤트에서 호출되거나 Animation Event에서 호출됩니다.
        /// </summary>
        public void SpawnProjectile(Vector3 targetPosition)
        {
            if (_visualController == null) return;

            // 투사체 경로 가져오기
            string? projectilePath = _visualController.GetProjectilePath();
            if (string.IsNullOrEmpty(projectilePath))
            {
                // 투사체가 없으면 근접 공격 (시각화 없음)
                return;
            }

            // 투사체 프리팹 로드
            GameObject projectilePrefab = Resources.Load<GameObject>(projectilePath);
            if (projectilePrefab == null)
            {
                Debug.LogWarning($"[UnitCombatController] Failed to load projectile prefab: {projectilePath}");
                return;
            }

            // 발사 위치 및 방향 계산
            Vector3 spawnPosition = _visualController.GetProjectileSpawnPosition();
            Vector3 direction = _visualController.GetProjectileDirection(targetPosition);

            // 투사체 인스턴스 생성
            GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.LookRotation(direction));
            
            // 투사체 이동 (시각화만)
            StartCoroutine(MoveProjectile(projectile, targetPosition, _projectileSpeed));

            // 투사체 자동 제거
            Destroy(projectile, _projectileLifetime);
        }

        /// <summary>
        /// 투사체 이동 (간단한 구현, 추후 Projectile 컴포넌트로 대체)
        /// </summary>
        private System.Collections.IEnumerator MoveProjectile(GameObject projectile, Vector3 targetPosition, float speed)
        {
            if (projectile == null) yield break;

            Vector3 startPosition = projectile.transform.position;
            float distance = Vector3.Distance(startPosition, targetPosition);
            float travelTime = distance / speed;
            float elapsed = 0f;

            while (elapsed < travelTime && projectile != null)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / travelTime;
                projectile.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
                yield return null;
            }

            // 도착 시 제거
            if (projectile != null)
            {
                Destroy(projectile);
            }
        }

        /// <summary>
        /// 스킬 이펙트 생성 (시각화 전용)
        /// </summary>
        private void SpawnSkillEffect()
        {
            if (_visualController == null) return;

            // 스킬 이펙트 위치
            Vector3 effectPosition = _visualController.GetSkillEffectPosition();

            // TODO: 스킬 이펙트 프리팹 로드 및 생성
            // 현재는 위치만 계산 (추후 VFX 시스템 연동)
            Debug.Log($"[UnitCombatController] Skill effect at position: {effectPosition}");
        }

        /// <summary>
        /// UnitInstance 프로퍼티 (외부 접근용)
        /// </summary>
        public UnitInstance? UnitInstance => _unitInstance;
    }
}
