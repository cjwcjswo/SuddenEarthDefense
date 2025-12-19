using UnityEngine;
using UnityEngine.EventSystems;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.UI
{
    public class SellZoneUI : MonoBehaviour, IDropHandler
    {
        [SerializeField] private GameObject _visualFeedback;

        private void Start()
        {
            // Usually hidden, shown when dragging starts
            if (_visualFeedback != null) _visualFeedback.SetActive(false);
        }

        public void OnDragStart()
        {
            if (_visualFeedback != null) _visualFeedback.SetActive(true);
        }

        public void OnDragEnd()
        {
            if (_visualFeedback != null) _visualFeedback.SetActive(false);
        }

        public void OnDrop(PointerEventData eventData)
        {
            // Handle Drop from UI Drag (BenchSlot)
            // Note: This requires the dragged object to implement IDragHandler and pass data
            
            // Assuming DragDropManager handles the logic, or we use standard Unity UI Drag
            // If DragDropManager is used, this OnDrop might not be triggered if Raycast is blocked or handled differently.
            
            // Let's rely on DragDropManager to detect if mouse is over SellZone.
        }

        public bool IsPointerOver(Vector2 screenPos)
        {
            RectTransform rect = GetComponent<RectTransform>();
            return RectTransformUtility.RectangleContainsScreenPoint(rect, screenPos);
        }
    }
}

