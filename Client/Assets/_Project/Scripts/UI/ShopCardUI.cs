using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Managers;

namespace SuddenEarthDefense.UI
{
    public class ShopCardUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Image _unitIconImage; // Placeholder for now
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _costText;
        [SerializeField] private TextMeshProUGUI _synergyText; // Class/Origin
        [SerializeField] private Button _buyButton;
        [SerializeField] private GameObject _ownedIndicator;

        [Header("Settings")]
        [SerializeField] private Color[] _tierColors = new Color[] 
        { 
            Color.gray,     // Tier 1
            Color.green,    // Tier 2
            Color.blue,     // Tier 3
            Color.magenta,  // Tier 4
            Color.yellow    // Tier 5
        };
        [SerializeField] private Color _emptySlotColor = new Color(0.2f, 0.2f, 0.2f, 1f); // 어두운 회색 (빈 슬롯)

        private int _slotIndex;
        private int? _unitId;
        private ShopUI _shopUI;

        public void Initialize(int slotIndex, ShopUI shopUI)
        {
            _slotIndex = slotIndex;
            _shopUI = shopUI;

            if (_buyButton != null)
            {
                _buyButton.onClick.AddListener(OnBuyClicked);
            }
        }

        public void SetUnit(int? unitId)
        {
            _unitId = unitId;

            if (unitId == null)
            {
                // Empty Slot - 빈 상태로 표시
                ShowEmptyState();
                return;
            }

            gameObject.SetActive(true);
            var unitData = GameManager.Instance.UnitDataTable.GetUnitData(unitId.Value);
            
            if (unitData != null)
            {
                UpdateVisuals(unitData);
            }
        }

        private void ShowEmptyState()
        {
            // 슬롯을 비활성화하지 않고 빈 상태로 표시
            gameObject.SetActive(true);

            // 텍스트 비우기
            if (_nameText != null) _nameText.text = "";
            if (_costText != null) _costText.text = "";
            if (_synergyText != null) _synergyText.text = "";

            // 배경색을 빈 슬롯 색상으로 변경
            if (_backgroundImage != null)
            {
                _backgroundImage.color = _emptySlotColor;
            }

            // 아이콘 숨기기
            if (_unitIconImage != null) _unitIconImage.gameObject.SetActive(false);

            // Owned Indicator 숨기기
            if (_ownedIndicator != null) _ownedIndicator.SetActive(false);

            // 구매 버튼 비활성화
            if (_buyButton != null)
            {
                _buyButton.interactable = false;
            }
        }

        private void UpdateVisuals(UnitData unitData)
        {
            // 슬롯 활성화
            gameObject.SetActive(true);

            // 텍스트 업데이트
            if (_nameText != null) _nameText.text = unitData.Name;
            if (_costText != null) _costText.text = $"{unitData.Cost}G";
            
            // Background Color based on Cost (Tier)
            if (_backgroundImage != null && unitData.Cost > 0 && unitData.Cost <= _tierColors.Length)
            {
                _backgroundImage.color = _tierColors[unitData.Cost - 1];
            }

            // 아이콘 표시 및 초상화 로드
            if (_unitIconImage != null)
            {
                _unitIconImage.gameObject.SetActive(true);
                
                // 초상화 로드
                string? skinId = SkinManager.Instance.GetCurrentSkin(unitData.Id);
                Sprite? portrait = PortraitManager.Instance.GetPortrait(unitData.Id, skinId);
                if (portrait != null)
                {
                    _unitIconImage.sprite = portrait;
                }
            }

            // Check if owned (캐시된 상태 사용)
            if (_ownedIndicator != null)
            {
                bool isOwned = GameManager.Instance.IsUnitOwned(unitData.Id);
                _ownedIndicator.SetActive(isOwned);
            }

            // Check affordability
            if (_buyButton != null)
            {
                bool canAfford = GameManager.Instance.CurrentGold >= unitData.Cost;
                _buyButton.interactable = canAfford;
                // Optional: Change text color if cannot afford
            }
        }

        private void OnBuyClicked()
        {
            if (_shopUI != null)
            {
                _shopUI.OnBuyUnitClicked(_slotIndex);
            }
        }
    }
}

