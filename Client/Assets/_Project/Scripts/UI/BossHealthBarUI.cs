using UnityEngine;
using TMPro;
using UnityEngine.UI;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Server;

namespace SuddenEarthDefense.UI
{
    /// <summary>
    /// 보스 HP바 UI
    /// 화면 상단 중앙에 거대한 보스 전용 체력바 표시
    /// </summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject _bossBarContainer; // 보스 바 전체 컨테이너
        [SerializeField] private TextMeshProUGUI _bossNameText;
        [SerializeField] private Image _bossHealthBar;
        [SerializeField] private TextMeshProUGUI _bossHealthText; // "HP: 50000 / 50000"
        [SerializeField] private TextMeshProUGUI _timeRemainingText; // 남은 시간 표시

        private long _currentBossInstanceId = -1;
        private bool _isBossActive = false;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (_bossBarContainer != null)
            {
                _bossBarContainer.SetActive(false);
            }

            // MonsterSpawnEvent 구독
            if (GameManager.Instance != null && GameManager.Instance.Server != null)
            {
                GameManager.Instance.Server.OnGameEvent += OnGameEvent;
            }
        }

        private void OnGameEvent(IGameEvent gameEvent)
        {
            if (gameEvent is MonsterSpawnEvent spawnEvent)
            {
                if (spawnEvent.Monster != null && spawnEvent.Monster.IsBoss)
                {
                    ShowBossBar(spawnEvent.Monster);
                }
            }
            else if (gameEvent is MonsterRemoveEvent removeEvent)
            {
                if (removeEvent.MonsterInstanceId == _currentBossInstanceId)
                {
                    HideBossBar();
                }
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null && GameManager.Instance.Server != null)
            {
                GameManager.Instance.Server.OnGameEvent -= OnGameEvent;
            }
        }

        private void Update()
        {
            if (!_isBossActive) return;

            UpdateBossHealthBar();
        }

        private void UpdateBossHealthBar()
        {
            if (GameManager.Instance == null) return;

            // ServerSimulator에서 보스 몬스터 찾기
            if (GameManager.Instance.Server is ServerSimulator serverSim)
            {
                var activeMonsters = serverSim.MonsterSpawner.GetActiveMonsters();
                MonsterInstance? bossMonster = null;

                foreach (var monster in activeMonsters)
                {
                    if (monster.IsBoss && monster.InstanceID == _currentBossInstanceId)
                    {
                        bossMonster = monster;
                        break;
                    }
                }

                if (bossMonster == null)
                {
                    // 보스가 사라짐
                    HideBossBar();
                    return;
                }

                // HP바 업데이트
                if (_bossHealthBar != null)
                {
                    float maxHP = bossMonster.Stats.MaxHP;
                    float fillAmount = maxHP > 0 ? bossMonster.CurrentHP / maxHP : 0f;
                    _bossHealthBar.fillAmount = fillAmount;
                }

                // HP 텍스트 업데이트
                if (_bossHealthText != null)
                {
                    float maxHP = bossMonster.Stats.MaxHP;
                    _bossHealthText.text = $"HP: {(int)bossMonster.CurrentHP} / {(int)maxHP}";
                }

                // TODO: 남은 시간 계산 (트랙 완주까지)
                // 현재는 MonsterMovement에서 계산이 필요함
                if (_timeRemainingText != null)
                {
                    _timeRemainingText.text = "Time: --:--";
                }
            }
        }

        /// <summary>
        /// 보스 바 표시 (MonsterSpawnEvent에서 호출)
        /// </summary>
        public void ShowBossBar(MonsterInstance bossMonster)
        {
            if (bossMonster == null || !bossMonster.IsBoss) return;

            _currentBossInstanceId = bossMonster.InstanceID;
            _isBossActive = true;

            if (_bossBarContainer != null)
            {
                _bossBarContainer.SetActive(true);
            }

            // 보스 이름 표시
            if (GameManager.Instance != null && GameManager.Instance.MonsterDataTable != null)
            {
                var monsterData = GameManager.Instance.MonsterDataTable.GetMonsterData(bossMonster.DataID);
                if (monsterData != null && _bossNameText != null)
                {
                    _bossNameText.text = monsterData.Name;
                }
            }
        }

        /// <summary>
        /// 보스 바 숨김
        /// </summary>
        public void HideBossBar()
        {
            _isBossActive = false;
            _currentBossInstanceId = -1;

            if (_bossBarContainer != null)
            {
                _bossBarContainer.SetActive(false);
            }
        }
    }
}

