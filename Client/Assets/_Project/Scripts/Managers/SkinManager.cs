using UnityEngine;
using System.Collections.Generic;
using SuddenEarthDefense.Core;

namespace SuddenEarthDefense.Managers
{
    /// <summary>
    /// 스킨 관리자
    /// 계정별 스킨 소유 상태 관리 및 현재 선택된 스킨 저장
    /// </summary>
    public class SkinManager : MonoBehaviour
    {
        private static SkinManager _instance;
        public static SkinManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<SkinManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("SkinManager");
                        _instance = go.AddComponent<SkinManager>();
                    }
                }
                return _instance;
            }
        }

        // 유닛별 현재 선택된 스킨 ID (로컬 저장)
        private Dictionary<int, string> _selectedSkins = new Dictionary<int, string>();

        // 계정별 소유 스킨 목록 (로컬 저장, 추후 서버 연동)
        private HashSet<string> _ownedSkins = new HashSet<string>();

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                LoadSkinData();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 스킨 데이터 로드 (로컬 저장소에서)
        /// </summary>
        private void LoadSkinData()
        {
            // TODO: PlayerPrefs 또는 파일 시스템에서 로드
            // 현재는 기본 스킨만 소유로 설정
            _ownedSkins.Add("DEFAULT");

            // 모든 유닛의 기본 스킨 선택
            if (GameManager.Instance != null && GameManager.Instance.UnitDataTable != null)
            {
                foreach (var unitData in GameManager.Instance.UnitDataTable.GetAllUnitData())
                {
                    _selectedSkins[unitData.Id] = "DEFAULT";
                }
            }
        }

        /// <summary>
        /// 스킨 저장 (로컬 저장소에)
        /// </summary>
        private void SaveSkinData()
        {
            // TODO: PlayerPrefs 또는 파일 시스템에 저장
        }

        /// <summary>
        /// 유닛의 현재 선택된 스킨 ID 조회
        /// </summary>
        public string GetCurrentSkin(int unitId)
        {
            if (_selectedSkins.TryGetValue(unitId, out string skinId))
            {
                return skinId;
            }

            // 기본 스킨 반환
            return "DEFAULT";
        }

        /// <summary>
        /// 유닛의 스킨 선택
        /// </summary>
        public bool SetSkin(int unitId, string skinId)
        {
            // 스킨 소유 여부 확인
            if (!IsSkinOwned(skinId))
            {
                Debug.LogWarning($"[SkinManager] Skin not owned: {skinId}");
                return false;
            }

            // 스킨 데이터 존재 여부 확인
            if (GameManager.Instance == null || GameManager.Instance.UnitSkinDataTable == null)
            {
                return false;
            }

            var skinData = GameManager.Instance.UnitSkinDataTable.GetSkinData(unitId, skinId);
            if (skinData == null)
            {
                Debug.LogWarning($"[SkinManager] SkinData not found for UnitID: {unitId}, SkinID: {skinId}");
                return false;
            }

            // 스킨 선택
            _selectedSkins[unitId] = skinId;
            SaveSkinData();

            return true;
        }

        /// <summary>
        /// 스킨 소유 여부 확인
        /// </summary>
        public bool IsSkinOwned(string skinId)
        {
            return _ownedSkins.Contains(skinId);
        }

        /// <summary>
        /// 스킨 소유 추가 (구매 등)
        /// </summary>
        public void AddOwnedSkin(string skinId)
        {
            _ownedSkins.Add(skinId);
            SaveSkinData();
        }

        /// <summary>
        /// 유닛의 사용 가능한 스킨 목록 조회
        /// </summary>
        public List<string> GetAvailableSkins(int unitId)
        {
            if (GameManager.Instance == null || GameManager.Instance.UnitSkinDataTable == null)
            {
                return new List<string>();
            }

            var allSkins = GameManager.Instance.UnitSkinDataTable.GetAllSkins(unitId);
            var availableSkins = new List<string>();

            foreach (var skin in allSkins)
            {
                if (IsSkinOwned(skin.SkinID))
                {
                    availableSkins.Add(skin.SkinID);
                }
            }

            return availableSkins;
        }
    }
}
