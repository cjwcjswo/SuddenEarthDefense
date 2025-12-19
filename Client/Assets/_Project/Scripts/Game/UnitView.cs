using UnityEngine;
using TMPro;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;
using SuddenEarthDefense.Managers;
using SuddenEarthDefense.Core;

namespace SuddenEarthDefense.Game
{
    public class UnitView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshPro _starLevelText; // 3D Text or World Canvas Text

        [Header("Settings")]
        [SerializeField] private Color _tier1Color = Color.white;
        [SerializeField] private Color _tier2Color = Color.green;
        [SerializeField] private Color _tier3Color = Color.blue;

        private UnitInstance _unitInstance;
        private UnitVisualController _visualController;

        public long InstanceID => _unitInstance != null ? _unitInstance.InstanceID : -1;

        private void Awake()
        {
            // UnitVisualController 자동 추가
            _visualController = GetComponent<UnitVisualController>();
            if (_visualController == null)
            {
                _visualController = gameObject.AddComponent<UnitVisualController>();
            }
        }

        public void Initialize(UnitInstance unit)
        {
            _unitInstance = unit;
            UpdateVisuals();
        }

        public void UpdateVisuals()
        {
            if (_unitInstance == null || GameManager.Instance == null) return;

            // UnitSkinDataTable 조회
            var skinDataTable = GameManager.Instance.UnitSkinDataTable;
            if (skinDataTable == null)
            {
                Debug.LogWarning("[UnitView] UnitSkinDataTable not found in GameManager");
                return;
            }

            // 스킨 ID 조회 (기본값: "DEFAULT")
            string? skinId = GetSkinID(_unitInstance);

            // 비주얼 로드 (등급별 모델 교체)
            if (_visualController != null)
            {
                _visualController.LoadVisual(_unitInstance.DataID, skinId, _unitInstance.StarLevel);

                // 공격 속도에 따른 애니메이션 배속 설정
                _visualController.SetAttackSpeed(_unitInstance.Stats.AS);
            }

            // Star Level Text (기존 로직 유지)
            if (_starLevelText != null)
            {
                _starLevelText.text = new string('★', _unitInstance.StarLevel);
                _starLevelText.color = GetColorByStarLevel(_unitInstance.StarLevel);
            }
        }

        /// <summary>
        /// 스킨 ID 조회 (UnitInstance에서 또는 기본값)
        /// </summary>
        private string? GetSkinID(UnitInstance unit)
        {
            // TODO: UnitInstance에 SkinID 필드 추가 시 사용
            // 현재는 기본 스킨만 사용
            return "DEFAULT";
        }

        private Color GetColorByStarLevel(int starLevel)
        {
            return starLevel switch
            {
                1 => _tier1Color,
                2 => _tier2Color,
                3 => _tier3Color,
                _ => _tier1Color
            };
        }

        public void PlayMergeEffect()
        {
            // TODO: Play Particle Effect
            Debug.Log($"Merge Effect Played on Unit {_unitInstance.InstanceID}");
            
            // 애니메이션 효과 (Dance 또는 특수 이펙트)
            if (_visualController != null)
            {
                _visualController.PlayAnim(UnitState.Dance);
            }
        }

        /// <summary>
        /// 애니메이션 재생 (외부에서 호출)
        /// </summary>
        public void PlayAnimation(UnitState state)
        {
            if (_visualController != null)
            {
                _visualController.PlayAnim(state);
            }
        }
    }
}

