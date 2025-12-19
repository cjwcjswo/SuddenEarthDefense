using UnityEngine;
using TMPro;
using UnityEngine.UI;
using SuddenEarthDefense.Core;

namespace SuddenEarthDefense.UI
{
    /// <summary>
    /// 몬스터 인구수 게이지 UI
    /// 화면 상단에 현재 몬스터 수 / 최대 허용치 표시
    /// </summary>
    public class MonsterPopulationUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI _populationText;
        [SerializeField] private Image _populationBar;
        [SerializeField] private Image _warningIndicator; // 70마리 이상 시 빨간색 점멸

        [Header("Settings")]
        [SerializeField] private int _warningThreshold = 70; // 경고 시작 임계값
        [SerializeField] private float _warningBlinkInterval = 0.5f; // 점멸 간격

        private const int MaxMonsterLimit = 80;
        private float _warningBlinkTimer = 0f;
        private bool _isWarningActive = false;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            UpdateDisplay();
        }

        private void Update()
        {
            UpdateDisplay();
            UpdateWarningBlink();
        }

        private void UpdateDisplay()
        {
            if (GameManager.Instance == null) return;

            // GameManager에서 활성 몬스터 수 가져오기
            int currentCount = GameManager.Instance.GetActiveMonsterCount();

            // 텍스트 업데이트
            if (_populationText != null)
            {
                _populationText.text = $"현재 몬스터 : {currentCount} / {MaxMonsterLimit}";
            }

            // 게이지 업데이트
            if (_populationBar != null)
            {
                float fillAmount = (float)currentCount / MaxMonsterLimit;
                _populationBar.fillAmount = fillAmount;
            }

            // 경고 상태 업데이트
            _isWarningActive = currentCount >= _warningThreshold;
            if (_warningIndicator != null)
            {
                _warningIndicator.gameObject.SetActive(_isWarningActive);
            }
        }

        private void UpdateWarningBlink()
        {
            if (!_isWarningActive || _warningIndicator == null) return;

            _warningBlinkTimer += Time.deltaTime;
            if (_warningBlinkTimer >= _warningBlinkInterval)
            {
                _warningBlinkTimer = 0f;
                // 알파 토글 (점멸 효과)
                var color = _warningIndicator.color;
                color.a = color.a > 0.5f ? 0.2f : 1.0f;
                _warningIndicator.color = color;
            }
        }
    }
}

