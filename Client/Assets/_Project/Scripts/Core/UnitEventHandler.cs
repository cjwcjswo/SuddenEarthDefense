using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Game;

namespace SuddenEarthDefense.Core
{
    /// <summary>
    /// 유닛 관련 이벤트 핸들러
    /// PlaceUnitEvent, RemoveUnitEvent, MoveUnitEvent, UnitUpgradeEvent 처리
    /// </summary>
    public class UnitEventHandler
    {
        private FieldManager _fieldManager;

        public UnitEventHandler(FieldManager fieldManager)
        {
            _fieldManager = fieldManager;
        }

        /// <summary>
        /// PlaceUnitEvent 처리
        /// </summary>
        public void HandlePlaceUnit(PlaceUnitEvent evt)
        {
            if (evt.Unit == null || _fieldManager == null) return;

            Debug.Log($"[UnitEventHandler] PlaceUnit: Unit {evt.Unit.InstanceID} placed at GridIndex {evt.GridIndex}");
            
            // 시각화 업데이트
            _fieldManager.UpdateAllVisuals();
        }

        /// <summary>
        /// RemoveUnitEvent 처리
        /// </summary>
        public void HandleRemoveUnit(RemoveUnitEvent evt)
        {
            if (_fieldManager == null) return;

            Debug.Log($"[UnitEventHandler] RemoveUnit: Unit {evt.UnitInstanceId} removed from GridIndex {evt.GridIndex}");
            
            // 시각화 업데이트
            _fieldManager.UpdateAllVisuals();
        }

        /// <summary>
        /// MoveUnitEvent 처리
        /// </summary>
        public void HandleMoveUnit(MoveUnitEvent evt)
        {
            if (_fieldManager == null) return;

            Debug.Log($"[UnitEventHandler] MoveUnit: Unit {evt.UnitInstanceId} moved from {evt.FromGridIndex} to {evt.ToGridIndex}");
            
            // 시각화 업데이트
            _fieldManager.UpdateAllVisuals();
        }

        /// <summary>
        /// UnitUpgradeEvent 처리
        /// </summary>
        public void HandleUnitUpgrade(UnitUpgradeEvent evt)
        {
            if (evt.UpgradedUnit == null || _fieldManager == null) return;

            Debug.Log($"[UnitEventHandler] UnitUpgrade: Unit {evt.UpgradedUnit.InstanceID} upgraded to Star Level {evt.NewStarLevel}");
            
            // 시각화 업데이트
            _fieldManager.UpdateAllVisuals();
        }
    }
}

