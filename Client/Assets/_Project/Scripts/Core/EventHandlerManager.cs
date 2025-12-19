using System;
using System.Collections.Generic;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Core
{
    /// <summary>
    /// 이벤트 핸들러 관리자
    /// 타입 안전한 이벤트 핸들러 등록 및 라우팅 시스템
    /// RegisterHandler<T> 패턴으로 구현
    /// </summary>
    public class EventHandlerManager
    {
        private Dictionary<Type, Delegate> _handlers = new Dictionary<Type, Delegate>();

        /// <summary>
        /// 이벤트 핸들러 등록
        /// </summary>
        /// <typeparam name="T">이벤트 타입 (IGameEvent를 구현해야 함)</typeparam>
        /// <param name="handler">이벤트 핸들러</param>
        public void RegisterHandler<T>(Action<T> handler) where T : IGameEvent
        {
            Type eventType = typeof(T);
            
            if (_handlers.TryGetValue(eventType, out var existingHandler))
            {
                // 기존 핸들러에 추가
                _handlers[eventType] = Delegate.Combine(existingHandler, handler);
            }
            else
            {
                // 새 핸들러 등록
                _handlers[eventType] = handler;
            }
        }

        /// <summary>
        /// 이벤트 핸들러 제거
        /// </summary>
        /// <typeparam name="T">이벤트 타입</typeparam>
        /// <param name="handler">제거할 이벤트 핸들러</param>
        public void UnregisterHandler<T>(Action<T> handler) where T : IGameEvent
        {
            Type eventType = typeof(T);
            
            if (_handlers.TryGetValue(eventType, out var existingHandler))
            {
                var newHandler = Delegate.Remove(existingHandler, handler);
                if (newHandler == null)
                {
                    _handlers.Remove(eventType);
                }
                else
                {
                    _handlers[eventType] = newHandler;
                }
            }
        }

        /// <summary>
        /// 이벤트 처리
        /// </summary>
        /// <param name="gameEvent">처리할 이벤트</param>
        public void HandleEvent(IGameEvent gameEvent)
        {
            if (gameEvent == null) return;

            Type eventType = gameEvent.GetType();
            
            if (_handlers.TryGetValue(eventType, out var handler))
            {
                // 동적 호출
                handler.DynamicInvoke(gameEvent);
            }
        }

        /// <summary>
        /// 모든 핸들러 제거
        /// </summary>
        public void Clear()
        {
            _handlers.Clear();
        }
    }
}

