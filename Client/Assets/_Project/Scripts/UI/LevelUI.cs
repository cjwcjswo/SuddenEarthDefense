using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SuddenEarthDefense.Core;
using UnityEngine.InputSystem;

namespace SuddenEarthDefense.UI
{
    public class LevelUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _xpText; // "current / required"
        [SerializeField] private Slider _xpSlider;
        [SerializeField] private Button _buyXpButton;
        [SerializeField] private TextMeshProUGUI _buyXpCostText;

        [Header("Settings")]
        [SerializeField] private int _xpBuyCost = 4;

        private void Start()
        {
            if (_buyXpButton != null)
            {
                _buyXpButton.onClick.AddListener(OnBuyXpClicked);
            }
            
            // Set cost text
            if (_buyXpCostText != null)
            {
                _buyXpCostText.text = $"{_xpBuyCost}G";
            }
        }

        private void Update()
        {
            UpdateDisplay();
            HandleInput();
        }

        private void UpdateDisplay()
        {
            if (GameManager.Instance == null) return;

            int level = GameManager.Instance.CurrentLevel;
            int currentXp = GameManager.Instance.CurrentExperience;

            // Level Text
            if (_levelText != null)
            {
                _levelText.text = $"Lv. {level}";
            }

            // XP (LevelDataTable에서 필요 경험치 조회)
            int reqXp = 0;
            if (GameManager.Instance.LevelDataTable != null)
            {
                reqXp = GameManager.Instance.LevelDataTable.GetRequiredXp(level);
            }
            
            if (_xpText != null)
            {
                if (level >= 9) // Max Level
                {
                    _xpText.text = "MAX";
                }
                else
                {
                    _xpText.text = $"{currentXp} / {reqXp}";
                }
            }

            if (_xpSlider != null)
            {
                if (level >= 9)
                {
                    _xpSlider.value = 1f;
                }
                else
                {
                    _xpSlider.value = reqXp > 0 ? (float)currentXp / reqXp : 0f;
                }
            }

            // Button Interactability
            if (_buyXpButton != null)
            {
                bool canBuy = GameManager.Instance.CurrentGold >= _xpBuyCost && level < 9;
                _buyXpButton.interactable = canBuy;
            }
        }

        private void HandleInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                OnBuyXpClicked();
            }
        }

        private void OnBuyXpClicked()
        {
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;
            
            // Validation
            if (GameManager.Instance.CurrentGold < _xpBuyCost) return;
            if (GameManager.Instance.CurrentLevel >= 9) return;

            // 서버에 Request 전송 (이벤트로 결과 받음)
            GameManager.Instance.Server.RequestBuyXP();
        }
    }
}

