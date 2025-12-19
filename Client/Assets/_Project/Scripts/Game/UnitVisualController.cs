using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Core;

namespace SuddenEarthDefense.Game
{
    /// <summary>
    /// 유닛 애니메이션 상태
    /// </summary>
    public enum UnitState
    {
        Idle,
        Attack,
        Skill,
        Dance
    }

    /// <summary>
    /// 유닛 비주얼 컨트롤러
    /// 등급별 모델 로드, 애니메이션 제어, 스킨 관리
    /// </summary>
    public class UnitVisualController : MonoBehaviour
    {
        [Header("Model Container")]
        [SerializeField] private Transform _modelContainer; // 모델이 생성될 부모 Transform

        [Header("Effect Points")]
        [SerializeField] private Transform _projectileSpawnPoint; // 투사체 발사 위치 (UnitPrefab에 고정)
        [SerializeField] private Transform _skillEffectPoint; // 스킬 이펙트 위치 (UnitPrefab에 고정)

        private Animator _animator;
        private GameObject _currentModel;
        private int _currentUnitId;
        private string _currentSkinId = "DEFAULT";
        private int _currentStarLevel = 1;
        
        // 모델에서 찾은 포인트들 (우선순위 높음)
        private Transform _modelProjectileSpawnPoint;
        private Transform _modelSkillEffectPoint;

        /// <summary>
        /// 현재 애니메이터
        /// </summary>
        public Animator Animator => _animator;

        /// <summary>
        /// 비주얼 로드 (모델 및 애니메이션)
        /// </summary>
        /// <param name="unitId">유닛 ID</param>
        /// <param name="skinId">스킨 ID (null이면 기본 스킨)</param>
        /// <param name="starLevel">등급 (1~3)</param>
        public void LoadVisual(int unitId, string? skinId, int starLevel)
        {
            if (GameManager.Instance == null || GameManager.Instance.UnitSkinDataTable == null)
            {
                Debug.LogError("[UnitVisualController] GameManager or UnitSkinDataTable is null");
                return;
            }

            // 스킨 데이터 조회
            var skinData = GameManager.Instance.UnitSkinDataTable.GetSkinData(unitId, skinId);
            if (skinData == null)
            {
                Debug.LogWarning($"[UnitVisualController] SkinData not found for UnitID: {unitId}, SkinID: {skinId ?? "DEFAULT"}");
                return;
            }

            // 등급별 모델 경로 가져오기
            string starKey = starLevel.ToString();
            if (!skinData.Models.TryGetValue(starKey, out string modelPath))
            {
                Debug.LogWarning($"[UnitVisualController] Model not found for StarLevel: {starLevel}, UnitID: {unitId}");
                return;
            }

            // 모델 컨테이너 자동 생성
            EnsureModelContainer();

            // 기존 모델 제거
            if (_currentModel != null)
            {
                Destroy(_currentModel);
                _currentModel = null;
                _animator = null;
                _modelProjectileSpawnPoint = null;
                _modelSkillEffectPoint = null;
            }

            // 새 모델 로드
            GameObject modelPrefab = Resources.Load<GameObject>(modelPath);
            if (modelPrefab == null)
            {
                Debug.LogError($"[UnitVisualController] Failed to load model prefab: {modelPath}. " +
                              $"Make sure the prefab is in Assets/Resources/ folder and the path in UnitSkinTable.json is correct.");
                return;
            }

            // 모델 인스턴스 생성 (ModelContainer 하위에)
            _currentModel = Instantiate(modelPrefab, _modelContainer);
            _currentModel.transform.localPosition = Vector3.zero;
            _currentModel.transform.localRotation = Quaternion.identity;
            _currentModel.transform.localScale = Vector3.one; // 스케일은 부모(UnitPrefab)에서 조정

            // Animator 가져오기
            _animator = _currentModel.GetComponent<Animator>();
            if (_animator == null)
            {
                _animator = _currentModel.GetComponentInChildren<Animator>();
            }

            if (_animator == null)
            {
                Debug.LogWarning($"[UnitVisualController] Animator not found in model: {modelPath}. " +
                                $"The model prefab should have an Animator component with Animator Controller assigned.");
            }

            // 투사체 발사 포인트 자동 설정
            SetupProjectileSpawnPoint(_currentModel);

            // 스킬 이펙트 포인트 자동 설정
            SetupSkillEffectPoint(_currentModel);

            // 스케일 조정 (등급별) - UnitPrefab 전체에 적용
            float scale = CalculateScale(starLevel);
            transform.localScale = Vector3.one * scale;

            // 상태 저장
            _currentUnitId = unitId;
            _currentSkinId = skinData.SkinID;
            _currentStarLevel = starLevel;
        }

        /// <summary>
        /// 모델 컨테이너 자동 생성
        /// </summary>
        private void EnsureModelContainer()
        {
            if (_modelContainer == null)
            {
                GameObject containerObj = new GameObject("ModelContainer");
                containerObj.transform.SetParent(transform);
                containerObj.transform.localPosition = Vector3.zero;
                containerObj.transform.localRotation = Quaternion.identity;
                containerObj.transform.localScale = Vector3.one;
                _modelContainer = containerObj.transform;
            }
        }

        /// <summary>
        /// 투사체 발사 포인트 자동 설정
        /// 모델에 "ProjectileSpawnPoint"라는 이름의 자식이 있으면 사용, 없으면 UnitPrefab의 기본 포인트 사용
        /// </summary>
        private void SetupProjectileSpawnPoint(GameObject model)
        {
            // 모델 내부에서 발사 포인트 찾기 (재귀)
            Transform spawnPoint = FindChildRecursive(model.transform, "ProjectileSpawnPoint");
            
            if (spawnPoint != null)
            {
                _modelProjectileSpawnPoint = spawnPoint;
            }
            else if (_projectileSpawnPoint == null)
            {
                // 기본 발사 포인트 생성 (모델 앞쪽)
                GameObject defaultPoint = new GameObject("ProjectileSpawnPoint");
                defaultPoint.transform.SetParent(transform);
                defaultPoint.transform.localPosition = new Vector3(0, 1, 0.5f); // 모델 앞쪽
                _projectileSpawnPoint = defaultPoint.transform;
            }
        }

        /// <summary>
        /// 스킬 이펙트 포인트 자동 설정
        /// 모델에 "SkillEffectPoint"라는 이름의 자식이 있으면 사용, 없으면 UnitPrefab의 기본 포인트 사용
        /// </summary>
        private void SetupSkillEffectPoint(GameObject model)
        {
            // 모델 내부에서 스킬 이펙트 포인트 찾기 (재귀)
            Transform effectPoint = FindChildRecursive(model.transform, "SkillEffectPoint");
            
            if (effectPoint != null)
            {
                _modelSkillEffectPoint = effectPoint;
            }
            else if (_skillEffectPoint == null)
            {
                // 기본 이펙트 포인트 생성 (유닛 위치)
                GameObject defaultPoint = new GameObject("SkillEffectPoint");
                defaultPoint.transform.SetParent(transform);
                defaultPoint.transform.localPosition = new Vector3(0, 1, 0); // 유닛 위치
                _skillEffectPoint = defaultPoint.transform;
            }
        }

        /// <summary>
        /// 자식 Transform 재귀 검색
        /// </summary>
        private Transform? FindChildRecursive(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                    return child;
                
                Transform? found = FindChildRecursive(child, name);
                if (found != null)
                    return found;
            }
            return null;
        }

        /// <summary>
        /// 등급별 스케일 계산
        /// 1성: 1.0, 2성: 1.2, 3성: 1.4
        /// </summary>
        private float CalculateScale(int starLevel)
        {
            return 1.0f + ((starLevel - 1) * 0.2f);
        }

        /// <summary>
        /// 애니메이션 재생
        /// </summary>
        /// <param name="state">재생할 상태</param>
        public void PlayAnim(UnitState state)
        {
            if (_animator == null) return;

            switch (state)
            {
                case UnitState.Idle:
                    _animator.SetTrigger("DoIdle");
                    break;
                case UnitState.Attack:
                    _animator.SetTrigger("DoAttack");
                    break;
                case UnitState.Skill:
                    _animator.SetTrigger("DoSkill");
                    break;
                case UnitState.Dance:
                    _animator.SetTrigger("DoDance");
                    break;
            }
        }

        /// <summary>
        /// 공격 속도에 따른 애니메이션 배속 설정
        /// </summary>
        /// <param name="attackSpeed">공격 속도 (초당 공격 횟수)</param>
        public void SetAttackSpeed(float attackSpeed)
        {
            if (_animator == null) return;

            // Attack 애니메이션의 속도 조정
            // Animator의 Speed 파라미터를 사용하거나, 애니메이션 클립의 Speed를 조정
            // 여기서는 Animator의 전체 속도를 조정하는 대신, Attack 상태의 속도만 조정하는 것이 좋음
            // 하지만 간단하게 전체 Animator 속도를 조정 (실제로는 Attack 클립만 조정해야 함)
            _animator.speed = attackSpeed;
        }

        /// <summary>
        /// 현재 모델 GameObject 반환
        /// </summary>
        public GameObject GetCurrentModel()
        {
            return _currentModel;
        }

        /// <summary>
        /// 투사체 경로 조회
        /// </summary>
        public string? GetProjectilePath()
        {
            if (GameManager.Instance == null || GameManager.Instance.UnitSkinDataTable == null)
            {
                return null;
            }

            var skinData = GameManager.Instance.UnitSkinDataTable.GetSkinData(_currentUnitId, _currentSkinId);
            return skinData?.Projectile;
        }

        /// <summary>
        /// 투사체 발사 위치 반환
        /// 모델의 포인트가 있으면 우선 사용, 없으면 UnitPrefab의 기본 포인트 사용
        /// </summary>
        public Vector3 GetProjectileSpawnPosition()
        {
            if (_modelProjectileSpawnPoint != null)
            {
                return _modelProjectileSpawnPoint.position;
            }
            
            if (_projectileSpawnPoint != null)
            {
                return _projectileSpawnPoint.position;
            }

            // 기본값: 유닛 위치 + 앞쪽 오프셋
            return transform.position + transform.forward * 0.5f + Vector3.up * 1f;
        }

        /// <summary>
        /// 스킬 이펙트 위치 반환
        /// 모델의 포인트가 있으면 우선 사용, 없으면 UnitPrefab의 기본 포인트 사용
        /// </summary>
        public Vector3 GetSkillEffectPosition()
        {
            if (_modelSkillEffectPoint != null)
            {
                return _modelSkillEffectPoint.position;
            }
            
            if (_skillEffectPoint != null)
            {
                return _skillEffectPoint.position;
            }

            // 기본값: 유닛 위치
            return transform.position + Vector3.up * 1f;
        }

        /// <summary>
        /// 투사체 발사 방향 반환 (타겟을 향한 방향)
        /// </summary>
        public Vector3 GetProjectileDirection(Vector3 targetPosition)
        {
            Vector3 spawnPos = GetProjectileSpawnPosition();
            Vector3 direction = (targetPosition - spawnPos).normalized;
            return direction;
        }

        private void OnDestroy()
        {
            if (_currentModel != null)
            {
                Destroy(_currentModel);
            }
        }
    }
}
