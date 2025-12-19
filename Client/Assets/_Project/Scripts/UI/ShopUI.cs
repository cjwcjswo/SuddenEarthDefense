using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using SuddenEarthDefense.Game;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.UI
{
    public class ShopUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ShopCardUI[] _shopCards; // 5 slots
        [SerializeField] private Button _rerollButton;
        [SerializeField] private Button _buyXpButton;
        [SerializeField] private Button _lockButton;
        [SerializeField] private TextMeshProUGUI _rerollCostText;
        [SerializeField] private TextMeshProUGUI _xpCostText;
        [SerializeField] private TextMeshProUGUI _lockText;

        [Header("Settings")]
        [SerializeField] private int _rerollCost = 2;
        [SerializeField] private int _xpCost = 4;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            // Initialize Cards
            for (int i = 0; i < _shopCards.Length; i++)
            {
                if (_shopCards[i] != null)
                {
                    _shopCards[i].Initialize(i, this);
                }
            }

            // Bind Buttons
            if (_rerollButton != null) _rerollButton.onClick.AddListener(OnRerollClicked);
            if (_buyXpButton != null) _buyXpButton.onClick.AddListener(OnBuyXpClicked);
            if (_lockButton != null) _lockButton.onClick.AddListener(OnLockClicked);

            // Initial UI Update
            UpdateUI();
            
            // Subscribe to events
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGoldChanged += OnGoldChanged;
                GameManager.Instance.OnShopStateChanged += OnShopStateChanged;
                GameManager.Instance.OnPlayerStateChanged += OnPlayerStateChanged;
            }
        }

        private void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.dKey.wasPressedThisFrame)
            {
                OnRerollClicked();
            }
            else if (keyboard.fKey.wasPressedThisFrame)
            {
                OnBuyXpClicked();
            }
        }

        private void OnGoldChanged(int newGold)
        {
            UpdateUI();
        }

        private void OnShopStateChanged()
        {
            UpdateUI();
        }

        private void OnPlayerStateChanged()
        {
            UpdateUI();
        }

        public void UpdateUI()
        {
            if (GameManager.Instance == null) return;

            // Update Cards (캐시된 상태 사용)
            var slots = GameManager.Instance.GetShopSlots();
            for (int i = 0; i < _shopCards.Length; i++)
            {
                if (_shopCards[i] != null)
                {
                    // 슬롯이 범위 내에 있으면 해당 유닛 ID 사용, 없으면 null (빈 상태)
                    int? unitId = (i < slots.Length) ? slots[i] : null;
                    _shopCards[i].SetUnit(unitId);
                }
            }

            // Update Buttons State
            int currentGold = GameManager.Instance.CurrentGold;
            
            if (_rerollButton != null) _rerollButton.interactable = currentGold >= _rerollCost;
            if (_buyXpButton != null) _buyXpButton.interactable = currentGold >= _xpCost;
            
            // Lock Text
            if (_lockText != null)
            {
                _lockText.text = GameManager.Instance.IsShopLocked ? "Locked" : "Lock";
            }
        }

        public void OnBuyUnitClicked(int slotIndex)
        {
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;

            // 서버에 Request 전송 (이벤트로 결과 받음)
            GameManager.Instance.Server.RequestBuyUnit(slotIndex);
            
            // UI 업데이트는 이벤트 핸들러에서 자동으로 처리됨
        }

        private void OnRerollClicked()
        {
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;
            if (GameManager.Instance.CurrentGold < _rerollCost) return;

            // 서버에 Request 전송 (이벤트로 결과 받음)
            GameManager.Instance.Server.RequestReroll();
        }

        private void OnBuyXpClicked()
        {
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;
            if (GameManager.Instance.CurrentGold < _xpCost) return;

            // 서버에 Request 전송 (이벤트로 결과 받음)
            GameManager.Instance.Server.RequestBuyXP();
        }

        private void OnLockClicked()
        {
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;
            
            // 서버에 Request 전송 (이벤트로 결과 받음)
            GameManager.Instance.Server.RequestToggleLock();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGoldChanged -= OnGoldChanged;
                GameManager.Instance.OnShopStateChanged -= OnShopStateChanged;
                GameManager.Instance.OnPlayerStateChanged -= OnPlayerStateChanged;
            }
        }
    }
}

