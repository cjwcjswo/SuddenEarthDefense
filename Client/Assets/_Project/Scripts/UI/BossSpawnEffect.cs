using UnityEngine;
using TMPro;
using UnityEngine.UI;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Server;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.UI
{
    /// <summary>
    /// 보스 등장 연출
    /// 보스 등장 시 화면 어두워짐, 경고음, 텍스트 연출
    /// </summary>
    public class BossSpawnEffect : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image _darkOverlay; // 화면 어두워지는 오버레이
        [SerializeField] private TextMeshProUGUI _bossWaveText; // "BOSS WAVE" 텍스트
        [SerializeField] private AudioSource _sirenAudioSource; // 경고음 재생용

        [Header("Settings")]
        [SerializeField] private float _effectDuration = 2.0f; // 연출 지속 시간
        [SerializeField] private float _fadeInDuration = 0.5f; // 페이드 인 시간
        [SerializeField] private float _fadeOutDuration = 0.5f; // 페이드 아웃 시간

        private float _effectTimer = 0f;
        private bool _isEffectActive = false;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (_darkOverlay != null)
            {
                var color = _darkOverlay.color;
                color.a = 0f;
                _darkOverlay.color = color;
                _darkOverlay.gameObject.SetActive(false);
            }

            if (_bossWaveText != null)
            {
                _bossWaveText.gameObject.SetActive(false);
            }

            // WaveStartEvent 구독
            if (GameManager.Instance != null && GameManager.Instance.Server != null)
            {
                GameManager.Instance.Server.OnGameEvent += OnGameEvent;
            }
        }

        private void OnGameEvent(IGameEvent gameEvent)
        {
            if (gameEvent is WaveStartEvent waveStartEvent)
            {
                // 보스 웨이브인지 확인
                if (GameManager.Instance != null && GameManager.Instance.Server is ServerSimulator serverSim)
                {
                    if (serverSim.WaveManager.IsBossWave(waveStartEvent.WaveNumber))
                    {
                        PlayBossSpawnEffect(waveStartEvent.WaveNumber);
                    }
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
            if (!_isEffectActive) return;

            _effectTimer += Time.deltaTime;

            if (_effectTimer <= _fadeInDuration)
            {
                // 페이드 인
                float alpha = _effectTimer / _fadeInDuration;
                UpdateOverlayAlpha(alpha);
            }
            else if (_effectTimer <= _effectDuration - _fadeOutDuration)
            {
                // 유지
                UpdateOverlayAlpha(1.0f);
            }
            else
            {
                // 페이드 아웃
                float remainingTime = _effectDuration - _effectTimer;
                float alpha = remainingTime / _fadeOutDuration;
                UpdateOverlayAlpha(alpha);

                if (_effectTimer >= _effectDuration)
                {
                    EndEffect();
                }
            }
        }

        private void UpdateOverlayAlpha(float alpha)
        {
            if (_darkOverlay != null)
            {
                var color = _darkOverlay.color;
                color.a = Mathf.Clamp01(alpha * 0.7f); // 최대 70% 어둡게
                _darkOverlay.color = color;
            }
        }

        private void EndEffect()
        {
            _isEffectActive = false;
            _effectTimer = 0f;

            if (_darkOverlay != null)
            {
                _darkOverlay.gameObject.SetActive(false);
            }

            if (_bossWaveText != null)
            {
                _bossWaveText.gameObject.SetActive(false);
            }

            if (_sirenAudioSource != null && _sirenAudioSource.isPlaying)
            {
                _sirenAudioSource.Stop();
            }
        }

        /// <summary>
        /// 보스 등장 연출 시작 (WaveStartEvent에서 호출)
        /// </summary>
        public void PlayBossSpawnEffect(int waveNumber)
        {
            _isEffectActive = true;
            _effectTimer = 0f;

            // 오버레이 활성화
            if (_darkOverlay != null)
            {
                _darkOverlay.gameObject.SetActive(true);
            }

            // 텍스트 표시
            if (_bossWaveText != null)
            {
                _bossWaveText.text = $"BOSS WAVE {waveNumber}";
                _bossWaveText.gameObject.SetActive(true);
            }

            // 경고음 재생
            if (_sirenAudioSource != null && _sirenAudioSource.clip != null)
            {
                _sirenAudioSource.Play();
            }
        }
    }
}

