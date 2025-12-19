using UnityEngine;
using System.Collections.Generic;
using SuddenEarthDefense.Core;

namespace SuddenEarthDefense.Managers
{
    /// <summary>
    /// 초상화 관리자
    /// 유닛 초상화 스프라이트 로드 및 캐싱
    /// </summary>
    public class PortraitManager : MonoBehaviour
    {
        private static PortraitManager _instance;
        public static PortraitManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<PortraitManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("PortraitManager");
                        _instance = go.AddComponent<PortraitManager>();
                    }
                }
                return _instance;
            }
        }

        private Dictionary<string, Sprite> _portraitCache = new Dictionary<string, Sprite>();

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 초상화 스프라이트 로드
        /// </summary>
        /// <param name="unitId">유닛 ID</param>
        /// <param name="skinId">스킨 ID (null이면 기본 스킨)</param>
        /// <returns>초상화 스프라이트, 없으면 null</returns>
        public Sprite? GetPortrait(int unitId, string? skinId = null)
        {
            if (GameManager.Instance == null || GameManager.Instance.UnitSkinDataTable == null)
            {
                Debug.LogError("[PortraitManager] GameManager or UnitSkinDataTable is null");
                return null;
            }

            // 스킨 데이터 조회
            var skinData = GameManager.Instance.UnitSkinDataTable.GetSkinData(unitId, skinId);
            if (skinData == null)
            {
                Debug.LogWarning($"[PortraitManager] SkinData not found for UnitID: {unitId}, SkinID: {skinId ?? "DEFAULT"}");
                return null;
            }

            // 캐시 키 생성
            string cacheKey = $"{unitId}_{skinData.SkinID}";

            // 캐시에서 조회
            if (_portraitCache.TryGetValue(cacheKey, out var cachedSprite))
            {
                return cachedSprite;
            }

            // 리소스에서 로드
            Sprite sprite = Resources.Load<Sprite>(skinData.PortraitPath);
            if (sprite == null)
            {
                Debug.LogWarning($"[PortraitManager] Failed to load portrait sprite: {skinData.PortraitPath}");
                return null;
            }

            // 캐시에 저장
            _portraitCache[cacheKey] = sprite;

            return sprite;
        }

        /// <summary>
        /// 캐시 클리어
        /// </summary>
        public void ClearCache()
        {
            _portraitCache.Clear();
        }

        /// <summary>
        /// 특정 유닛의 초상화 캐시 제거
        /// </summary>
        public void RemovePortraitCache(int unitId, string? skinId = null)
        {
            if (GameManager.Instance == null || GameManager.Instance.UnitSkinDataTable == null)
            {
                return;
            }

            var skinData = GameManager.Instance.UnitSkinDataTable.GetSkinData(unitId, skinId);
            if (skinData != null)
            {
                string cacheKey = $"{unitId}_{skinData.SkinID}";
                _portraitCache.Remove(cacheKey);
            }
        }
    }
}
