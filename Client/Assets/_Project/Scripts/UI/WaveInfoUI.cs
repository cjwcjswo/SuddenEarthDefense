using UnityEngine;
using TMPro;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Server;

namespace SuddenEarthDefense.UI
{
    /// <summary>
    /// 웨이브 정보 UI
    /// 현재 웨이브 번호, 준비 시간, 남은 시간 표시
    /// </summary>
    public class WaveInfoUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI _waveNumberText;
        [SerializeField] private TextMeshProUGUI _preparationTimeText; // 준비 시간 카운트다운
        [SerializeField] private TextMeshProUGUI _waveTimeRemainingText; // 웨이브 남은 시간

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            UpdateDisplay();
        }

        private void Update()
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (GameManager.Instance == null) return;

            // ServerSimulator에서 웨이브 정보 가져오기
            if (GameManager.Instance.Server is ServerSimulator serverSim)
            {
                var waveManager = serverSim.WaveManager;

                // 웨이브 번호 표시
                if (_waveNumberText != null)
                {
                    int currentWave = waveManager.CurrentWave;
                    _waveNumberText.text = $"Wave {currentWave}";
                }

                // 준비 시간 표시
                if (_preparationTimeText != null)
                {
                    if (waveManager.IsWavePreparation)
                    {
                        float timeRemaining = waveManager.GetWavePreparationTimeRemaining();
                        _preparationTimeText.text = $"Preparing... {timeRemaining:F1}s";
                    }
                    else
                    {
                        _preparationTimeText.text = "";
                    }
                }

                // 웨이브 남은 시간 표시
                if (_waveTimeRemainingText != null)
                {
                    if (waveManager.IsWaveActive)
                    {
                        float timeRemaining = waveManager.GetWaveTimeRemaining();
                        int minutes = Mathf.FloorToInt(timeRemaining / 60);
                        int seconds = Mathf.FloorToInt(timeRemaining % 60);
                        _waveTimeRemainingText.text = $"Time: {minutes:D2}:{seconds:D2}";
                    }
                    else
                    {
                        _waveTimeRemainingText.text = "";
                    }
                }
            }
        }
    }
}

