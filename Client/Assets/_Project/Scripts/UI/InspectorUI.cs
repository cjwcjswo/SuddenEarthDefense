using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Managers;
using SuddenEarthDefense.Managers;

namespace SuddenEarthDefense.UI
{
    /// <summary>
    /// 정보 패널 UI 관리자
    /// 유닛 또는 몬스터를 클릭했을 때 화면 우측에 상세 정보를 표시합니다.
    /// </summary>
    public class InspectorUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject _unitPanelRoot;
        [SerializeField] private GameObject _monsterPanelRoot;
        [SerializeField] private RectTransform _panelRectTransform;

        [Header("Unit Panel Components")]
        [SerializeField] private Image _unitPortrait;
        [SerializeField] private TextMeshProUGUI _unitNameText;
        [SerializeField] private Transform _unitStarsLayout;
        [SerializeField] private TextMeshProUGUI _unitTypeText;
        
        [Header("Unit Stats")]
        [SerializeField] private TextMeshProUGUI _unitADText;
        [SerializeField] private TextMeshProUGUI _unitAPText;
        [SerializeField] private TextMeshProUGUI _unitASText;
        [SerializeField] private TextMeshProUGUI _unitRangeText;
        [SerializeField] private Image _unitManaBar;
        [SerializeField] private TextMeshProUGUI _unitManaText;
        [SerializeField] private TextMeshProUGUI _unitCritText;
        
        [Header("Unit Skill")]
        [SerializeField] private Image _unitSkillIcon;
        [SerializeField] private TextMeshProUGUI _unitSkillNameText;
        [SerializeField] private TextMeshProUGUI _unitSkillDescriptionText;
        
        [Header("Unit Footer")]
        [SerializeField] private Button _unitSellButton;
        [SerializeField] private TextMeshProUGUI _unitSellButtonText;

        [Header("Monster Panel Components")]
        [SerializeField] private Image _monsterPortrait;
        [SerializeField] private TextMeshProUGUI _monsterNameText;
        [SerializeField] private TextMeshProUGUI _monsterTypeText;
        [SerializeField] private GameObject _monsterBossIcon;
        
        [Header("Monster Stats")]
        [SerializeField] private TextMeshProUGUI _monsterHPText;
        [SerializeField] private TextMeshProUGUI _monsterDEFText;
        [SerializeField] private TextMeshProUGUI _monsterMRText;
        [SerializeField] private TextMeshProUGUI _monsterMSText;
        [SerializeField] private TextMeshProUGUI _monsterTenacityText;
        
        [Header("Monster Traits")]
        [SerializeField] private GameObject _monsterTraitsArea;
        [SerializeField] private TextMeshProUGUI _monsterTraitDescriptionText;

        [Header("Animation Settings")]
        [SerializeField] private float _slideDuration = 0.2f;
        [SerializeField] private AnimationCurve _slideInCurve;
        [SerializeField] private AnimationCurve _slideOutCurve;

        private UnitInstance _currentUnit;
        private MonsterInstance _currentMonster;
        private bool _isVisible = false;
        private Coroutine _slideCoroutine;
        private float _panelWidth = 400f;

        private void Awake()
        {
            // 패널 너비 저장
            if (_panelRectTransform != null)
            {
                _panelWidth = _panelRectTransform.rect.width;
            }

            // 초기 상태: 패널 숨김 (화면 밖)
            if (_panelRectTransform != null)
            {
                Vector3 pos = _panelRectTransform.anchoredPosition;
                pos.x = _panelWidth;
                _panelRectTransform.anchoredPosition = pos;
            }

            // 애니메이션 커브 초기화 (Inspector에서 설정되지 않은 경우)
            if (_slideInCurve == null || _slideInCurve.keys.Length == 0)
            {
                _slideInCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
                _slideInCurve.keys[0].outTangent = 0f; // EaseOut 효과
                _slideInCurve.keys[1].inTangent = 0f;
            }

            if (_slideOutCurve == null || _slideOutCurve.keys.Length == 0)
            {
                _slideOutCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
                _slideOutCurve.keys[0].outTangent = 2f; // EaseIn 효과
                _slideOutCurve.keys[1].inTangent = 2f;
            }

            // 판매 버튼 이벤트 연결
            if (_unitSellButton != null)
            {
                _unitSellButton.onClick.AddListener(OnSellButtonClicked);
            }
        }

        private void Update()
        {
            // 실시간 스탯 갱신
            if (_isVisible)
            {
                if (_currentUnit != null)
                {
                    UpdateUnitDynamicStats();
                }
                else if (_currentMonster != null)
                {
                    UpdateMonsterDynamicStats();
                }
            }
        }

        /// <summary>
        /// 유닛 정보 표시
        /// </summary>
        public void ShowUnitInfo(UnitInstance unit)
        {
            if (unit == null || GameManager.Instance == null) return;

            _currentUnit = unit;
            _currentMonster = null;

            // 데이터 테이블에서 유닛 정보 로드
            var unitData = GameManager.Instance.UnitDataTable.GetUnitData(unit.DataID);
            if (unitData == null)
            {
                Debug.LogWarning($"[InspectorUI] UnitData not found for ID: {unit.DataID}");
                return;
            }

            // 패널 전환
            if (_monsterPanelRoot != null) _monsterPanelRoot.SetActive(false);
            if (_unitPanelRoot != null) _unitPanelRoot.SetActive(true);

            // 헤더 정보
            UpdateUnitHeader(unit, unitData);

            // 스탯 정보
            UpdateUnitStats(unit, unitData);

            // 스킬 정보 (기본 텍스트)
            UpdateUnitSkill(unitData);

            // 판매 버튼
            UpdateSellButton(unit, unitData);

            // 패널 표시 애니메이션
            Show();
        }

        /// <summary>
        /// 몬스터 정보 표시
        /// </summary>
        public void ShowMonsterInfo(MonsterInstance monster)
        {
            if (monster == null || GameManager.Instance == null) return;

            _currentUnit = null;
            _currentMonster = monster;

            // 데이터 테이블에서 몬스터 정보 로드
            var monsterData = GameManager.Instance.MonsterDataTable.GetMonsterData(monster.DataID);
            if (monsterData == null)
            {
                Debug.LogWarning($"[InspectorUI] MonsterData not found for ID: {monster.DataID}");
                return;
            }

            // 패널 전환
            if (_unitPanelRoot != null) _unitPanelRoot.SetActive(false);
            if (_monsterPanelRoot != null) _monsterPanelRoot.SetActive(true);

            // 헤더 정보
            UpdateMonsterHeader(monster, monsterData);

            // 스탯 정보
            UpdateMonsterStats(monster, monsterData);

            // 특성 정보
            UpdateMonsterTraits(monsterData);

            // 패널 표시 애니메이션
            Show();
        }

        /// <summary>
        /// 패널 숨김
        /// </summary>
        public void Hide()
        {
            _currentUnit = null;
            _currentMonster = null;
            _isVisible = false;

            // 패널 숨김 애니메이션
            if (_slideCoroutine != null)
            {
                StopCoroutine(_slideCoroutine);
            }
            _slideCoroutine = StartCoroutine(SlideOutCoroutine());
        }

        private void Show()
        {
            _isVisible = true;

            if (_slideCoroutine != null)
            {
                StopCoroutine(_slideCoroutine);
            }
            _slideCoroutine = StartCoroutine(SlideInCoroutine());
        }

        private IEnumerator SlideInCoroutine()
        {
            if (_panelRectTransform == null) yield break;

            Vector3 startPos = _panelRectTransform.anchoredPosition;
            startPos.x = _panelWidth;
            Vector3 endPos = startPos;
            endPos.x = 0f;

            float elapsed = 0f;
            while (elapsed < _slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _slideDuration;
                float curveValue = _slideInCurve.Evaluate(t);
                _panelRectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, curveValue);
                yield return null;
            }

            _panelRectTransform.anchoredPosition = endPos;
            _slideCoroutine = null;
        }

        private IEnumerator SlideOutCoroutine()
        {
            if (_panelRectTransform == null) yield break;

            Vector3 startPos = _panelRectTransform.anchoredPosition;
            Vector3 endPos = startPos;
            endPos.x = _panelWidth;

            float elapsed = 0f;
            while (elapsed < _slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _slideDuration;
                float curveValue = _slideOutCurve.Evaluate(t);
                _panelRectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, curveValue);
                yield return null;
            }

            _panelRectTransform.anchoredPosition = endPos;
            _slideCoroutine = null;
        }

        private void UpdateUnitHeader(UnitInstance unit, UnitData data)
        {
            // 이름
            if (_unitNameText != null)
            {
                _unitNameText.text = data.Name;
            }

            // 등급 (별)
            if (_unitStarsLayout != null)
            {
                // 기존 별 제거
                foreach (Transform child in _unitStarsLayout)
                {
                    Destroy(child.gameObject);
                }

                // 별 생성
                for (int i = 0; i < unit.StarLevel; i++)
                {
                    GameObject star = new GameObject("Star");
                    star.transform.SetParent(_unitStarsLayout, false);
                    TextMeshProUGUI starText = star.AddComponent<TextMeshProUGUI>();
                    starText.text = "★";
                    starText.fontSize = 20;
                    starText.color = Color.yellow;
                    starText.alignment = TextAlignmentOptions.Center;
                }
            }

            // 타입 (기본값, 추후 확장)
            if (_unitTypeText != null)
            {
                _unitTypeText.text = "물리 / 원거리";
            }

            // 초상화 로드
            if (_unitPortrait != null)
            {
                string? skinId = Managers.SkinManager.Instance.GetCurrentSkin(unit.DataID);
                Sprite? portrait = PortraitManager.Instance.GetPortrait(unit.DataID, skinId);
                if (portrait != null)
                {
                    _unitPortrait.sprite = portrait;
                }
            }
        }

        private void UpdateUnitStats(UnitInstance unit, UnitData data)
        {
            var stats = unit.Stats;

            // 공격력 (AD)
            if (_unitADText != null)
            {
                _unitADText.text = $"⚔️ {stats.AD:F0}";
            }

            // 주문력 (AP)
            if (_unitAPText != null)
            {
                _unitAPText.text = $"✨ {stats.AP:F0}%";
            }

            // 공격 속도 (AS)
            if (_unitASText != null)
            {
                _unitASText.text = $"🏹 {stats.AS:F2}";
            }

            // 사거리 (Range)
            if (_unitRangeText != null)
            {
                _unitRangeText.text = $"🎯 {stats.Range}";
            }

            // 마나 (Mana)
            if (_unitManaText != null)
            {
                _unitManaText.text = $"💧 {(int)unit.CurrentMP} / {(int)stats.MaxMP}";
            }

            if (_unitManaBar != null)
            {
                float fillAmount = stats.MaxMP > 0 ? unit.CurrentMP / stats.MaxMP : 0f;
                _unitManaBar.fillAmount = fillAmount;
            }

            // 치명타 (Crit)
            if (_unitCritText != null)
            {
                _unitCritText.text = $"💥 {stats.CritRate * 100f:F0}% / {stats.CritDmg * 100f:F0}%";
            }
        }

        private void UpdateUnitDynamicStats()
        {
            if (_currentUnit == null) return;

            var stats = _currentUnit.Stats;

            // 마나 바 실시간 업데이트
            if (_unitManaText != null)
            {
                _unitManaText.text = $"💧 {(int)_currentUnit.CurrentMP} / {(int)stats.MaxMP}";
            }

            if (_unitManaBar != null)
            {
                float fillAmount = stats.MaxMP > 0 ? _currentUnit.CurrentMP / stats.MaxMP : 0f;
                _unitManaBar.fillAmount = fillAmount;
            }
        }

        private void UpdateUnitSkill(UnitData data)
        {
            // 스킬 정보 (기본 텍스트, 추후 확장)
            if (_unitSkillNameText != null)
            {
                _unitSkillNameText.text = "기본 공격";
            }

            if (_unitSkillDescriptionText != null)
            {
                _unitSkillDescriptionText.text = "적에게 물리 피해를 입힙니다.";
            }

            // 스킬 아이콘 (추후 스프라이트 로드)
            // if (_unitSkillIcon != null) { ... }
        }

        private void UpdateSellButton(UnitInstance unit, UnitData data)
        {
            if (_unitSellButton == null) return;

            // 판매 가격 계산 (등급별)
            int sellPrice = UnitStatCalculator.CalculateSellPrice(data.Cost, unit.StarLevel);

            if (_unitSellButtonText != null)
            {
                _unitSellButtonText.text = $"판매: +{sellPrice} Gold";
            }

            // 전투 중 비활성화 (추후 전투 상태 확인 로직 추가)
            // _unitSellButton.interactable = !IsInCombat();
        }

        private void OnSellButtonClicked()
        {
            if (_currentUnit == null || GameManager.Instance == null || GameManager.Instance.Server == null) return;

            // 서버에 판매 요청
            GameManager.Instance.Server.RequestSellUnit(_currentUnit.InstanceID);

            // 패널 숨김
            Hide();
        }

        private void UpdateMonsterHeader(MonsterInstance monster, MonsterData data)
        {
            // 이름
            if (_monsterNameText != null)
            {
                _monsterNameText.text = data.Name;
            }

            // 타입
            if (_monsterTypeText != null)
            {
                _monsterTypeText.text = data.IsBoss ? "보스 (BOSS)" : "일반";
            }

            // 보스 아이콘
            if (_monsterBossIcon != null)
            {
                _monsterBossIcon.SetActive(data.IsBoss);
            }

            // 초상화 로드 (몬스터는 기본 스킨만 사용)
            if (_monsterPortrait != null)
            {
                Sprite? portrait = PortraitManager.Instance.GetPortrait(monster.DataID, "DEFAULT");
                if (portrait != null)
                {
                    _monsterPortrait.sprite = portrait;
                }
            }
        }

        private void UpdateMonsterStats(MonsterInstance monster, MonsterData data)
        {
            var stats = monster.Stats;

            // 체력 (HP)
            if (_monsterHPText != null)
            {
                _monsterHPText.text = $"❤️ {(int)monster.CurrentHP} / {(int)stats.MaxHP}";
            }

            // 방어력 (DEF)
            if (_monsterDEFText != null)
            {
                float mitigation = stats.CalcMitigation(0f);
                float reductionPercent = (1f - mitigation) * 100f;
                _monsterDEFText.text = $"🛡️ {stats.Def:F0} ({reductionPercent:F1}% 감소)";
            }

            // 마법 저항 (MR)
            if (_monsterMRText != null)
            {
                float mitigation = stats.CalcMagicMitigation(0f);
                float reductionPercent = (1f - mitigation) * 100f;
                _monsterMRText.text = $"🔮 {stats.Mr:F0} ({reductionPercent:F1}% 감소)";
            }

            // 이동 속도 (MS)
            if (_monsterMSText != null)
            {
                _monsterMSText.text = $"🦶 {stats.MoveSpeed:F1}";
            }

            // 강인함 (Tenacity)
            if (_monsterTenacityText != null)
            {
                _monsterTenacityText.text = $"🛡️ {stats.Tenacity * 100f:F0}%";
            }
        }

        private void UpdateMonsterDynamicStats()
        {
            if (_currentMonster == null) return;

            var stats = _currentMonster.Stats;

            // HP 실시간 업데이트
            if (_monsterHPText != null)
            {
                _monsterHPText.text = $"❤️ {(int)_currentMonster.CurrentHP} / {(int)stats.MaxHP}";
            }
        }

        private void UpdateMonsterTraits(MonsterData data)
        {
            // 특성 정보 (보스/특수 몬스터용, 기본적으로 비활성화)
            if (_monsterTraitsArea != null)
            {
                _monsterTraitsArea.SetActive(data.IsBoss);

                if (data.IsBoss && _monsterTraitDescriptionText != null)
                {
                    // 보스 특성 설명 (추후 확장)
                    _monsterTraitDescriptionText.text = "보스 몬스터는 강력한 능력을 가지고 있습니다.";
                }
            }
        }
    }
}

