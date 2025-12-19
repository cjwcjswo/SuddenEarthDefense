using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Game;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Input
{
    public class InputManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private LayerMask _tileLayer; // Set this in Inspector

        private Camera _mainCamera;
        private UnitInstance _draggedUnit;
        private GameObject _draggedVisual;
        private Vector3 _originalPos;
        private bool _isDraggingFromField;

        private FieldManager _fieldManager;

        private void Start()
        {
            _mainCamera = Camera.main;
            _fieldManager = FindFirstObjectByType<FieldManager>();
            
            // Default Tile Layer if not set (Assuming Layer 0 'Default' for now if specific layer not found)
            if (_tileLayer == 0)
                _tileLayer = LayerMask.GetMask("Default");
        }

        private void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                OnPointerDown();
            }
            else if (mouse.leftButton.isPressed)
            {
                OnDrag();
            }
            else if (mouse.leftButton.wasReleasedThisFrame)
            {
                OnPointerUp();
            }
        }

        private void OnPointerDown()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            if (GameManager.Instance == null) return;
            if (_mainCamera == null) return;

            Ray ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            
            // Check for Tile (assuming Unit doesn't have collider, or we hit Tile underneath)
            // Ideally check Unit collider first if exists.
            
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, _tileLayer))
            {
                var tile = hit.collider.GetComponent<TileSlot>();
                if (tile != null)
                {
                    // Check if unit is on this tile (캐시된 상태 사용)
                    var unit = GameManager.Instance?.GetUnitByGridIndex(tile.GridIndex);
                    if (unit != null)
                    {
                        StartDrag(unit, true);
                    }
                }
            }
        }

        private void StartDrag(UnitInstance unit, bool fromField)
        {
            _draggedUnit = unit;
            _isDraggingFromField = fromField;

            // Get visual from FieldManager (Need to expose or find it)
            // For now, let's just use a simple find or ask FieldManager
            // Since FieldManager keeps _unitVisuals private, we should add a getter.
            // But I didn't add it in FieldManager.cs.
            // I'll implement a workaround or update FieldManager later.
            // For now, I'll rely on FieldManager.UpdateFieldVisuals() to refresh position after drop.
            // But for dragging visual feedback, I need to move it.
            
            // Since I cannot modify FieldManager in this turn without another write, 
            // I'll skip visual drag feedback for this specific step or do a best-effort find.
            var visual = GameObject.Find($"Unit_{unit.InstanceID}");
            if (visual != null)
            {
                _draggedVisual = visual;
                _originalPos = visual.transform.position;
                // Lift effect
                _draggedVisual.transform.position += Vector3.up * 1f;
            }
        }

        private void OnDrag()
        {
            if (_draggedUnit == null || _draggedVisual == null) return;
            if (_mainCamera == null) return;

            Ray ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane ground = new Plane(Vector3.up, Vector3.zero);
            if (ground.Raycast(ray, out float enter))
            {
                Vector3 point = ray.GetPoint(enter);
                _draggedVisual.transform.position = new Vector3(point.x, 1f, point.z); // Maintain height
            }
        }

        private void OnPointerUp()
        {
            if (_draggedUnit == null) return;
            if (GameManager.Instance == null) return;
            if (_mainCamera == null) return;

            bool actionTaken = false;
            Ray ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, _tileLayer))
            {
                var tile = hit.collider.GetComponent<TileSlot>();
                if (tile != null && GameManager.Instance != null && GameManager.Instance.Server != null)
                {
                    if (_isDraggingFromField)
                    {
                        // Move within Field (서버에 Request 전송)
                        GameManager.Instance.Server.RequestPlaceUnit(_draggedUnit.InstanceID, tile.GridIndex);
                        actionTaken = true;
                    }
                }
            }

            // Reset visual if action failed
            if (!actionTaken && _draggedVisual != null)
            {
                _draggedVisual.transform.position = _originalPos;
            }
            
            _draggedUnit = null;
            _draggedVisual = null;
            
            // Refresh visuals to snap to grid
            if (_fieldManager != null)
                _fieldManager.UpdateAllVisuals();
        }
    }
}

