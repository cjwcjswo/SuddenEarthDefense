using UnityEngine;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Core
{
    /// <summary>
    /// 게임 상태 관련 이벤트 핸들러
    /// GameStateUpdateEvent, WaveStartEvent, WaveEndEvent, GameOverEvent 처리
    /// </summary>
    public class GameEventHandler
    {
        private GameManager _gameManager;

        public GameEventHandler(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        /// <summary>
        /// GameStateUpdateEvent 처리 (레거시, PlayerStateUpdateEvent로 대체됨)
        /// </summary>
        public void HandleGameStateUpdate(GameStateUpdateEvent evt)
        {
            if (_gameManager == null) return;

            Debug.Log($"[GameEventHandler] GameStateUpdate: Gold={evt.Gold}, Level={evt.Level}, Exp={evt.Experience}");
            
            // PlayerStateUpdateEvent와 동일하게 처리
            _gameManager.UpdatePlayerState(evt.Gold, evt.Level, evt.Experience);
        }

        /// <summary>
        /// PlayerStateUpdateEvent 처리
        /// </summary>
        public void HandlePlayerStateUpdate(PlayerStateUpdateEvent evt)
        {
            if (_gameManager == null) return;

            Debug.Log($"[GameEventHandler] PlayerStateUpdate: Gold={evt.Gold}, Level={evt.Level}, Exp={evt.Experience}");
            
            _gameManager.UpdatePlayerState(evt.Gold, evt.Level, evt.Experience);
        }

        /// <summary>
        /// ShopStateUpdateEvent 처리
        /// </summary>
        public void HandleShopStateUpdate(ShopStateUpdateEvent evt)
        {
            if (_gameManager == null) return;

            Debug.Log($"[GameEventHandler] ShopStateUpdate: Locked={evt.IsLocked}");
            
            if (evt.ShopSlots != null)
            {
                _gameManager.UpdateShopState(evt.ShopSlots, evt.IsLocked);
            }
        }

        /// <summary>
        /// InventoryStateUpdateEvent 처리
        /// </summary>
        public void HandleInventoryStateUpdate(InventoryStateUpdateEvent evt)
        {
            if (_gameManager == null) return;

            Debug.Log($"[GameEventHandler] InventoryStateUpdate: {evt.AllUnits?.Count ?? 0} units");
            
            if (evt.AllUnits != null)
            {
                _gameManager.UpdateInventoryState(evt.AllUnits);
            }
        }

        /// <summary>
        /// GameErrorEvent 처리
        /// </summary>
        public void HandleGameError(GameErrorEvent evt)
        {
            Debug.LogWarning($"[GameEventHandler] GameError: [{evt.ErrorCode}] {evt.ErrorMessage} (Request: {evt.RequestType})");
            
            // TODO: 에러 UI 표시
        }

        /// <summary>
        /// WaveStartEvent 처리
        /// </summary>
        public void HandleWaveStart(WaveStartEvent evt)
        {
            Debug.Log($"[GameEventHandler] WaveStart: Wave {evt.WaveNumber} started");
        }

        /// <summary>
        /// WaveEndEvent 처리
        /// </summary>
        public void HandleWaveEnd(WaveEndEvent evt)
        {
            Debug.Log($"[GameEventHandler] WaveEnd: Wave {evt.WaveNumber} ended");
        }

        /// <summary>
        /// GameOverEvent 처리
        /// </summary>
        public void HandleGameOver(GameOverEvent evt)
        {
            Debug.LogWarning($"[GameEventHandler] GameOver: {evt.Reason}");
            
            // TODO: 게임 오버 UI 표시
        }
    }
}

