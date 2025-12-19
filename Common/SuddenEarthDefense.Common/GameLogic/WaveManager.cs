using System;
using System.Collections.Generic;
using System.Linq;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 웨이브 관리자
    /// 웨이브 진행 및 보스 웨이브 판정
    /// </summary>
    public class WaveManager
    {
        private Dictionary<int, WaveData> _waveDataMap = new Dictionary<int, WaveData>();
        private int _currentWave = 0;
        private bool _isWaveActive = false;
        private bool _isWavePreparation = false;
        private float _preparationTimer = 0f;
        private float _waveTimer = 0f;

        /// <summary>웨이브 준비 시간 (초)</summary>
        private const float WavePreparationTime = 3.0f;

        /// <summary>웨이브 시간 제한 (초)</summary>
        private const float WaveTimeLimit = 60.0f;

        /// <summary>현재 웨이브 번호</summary>
        public int CurrentWave => _currentWave;

        /// <summary>웨이브 진행 중 여부</summary>
        public bool IsWaveActive => _isWaveActive;

        /// <summary>웨이브 준비 중 여부</summary>
        public bool IsWavePreparation => _isWavePreparation;

        /// <summary>
        /// 웨이브 데이터 추가
        /// </summary>
        public void AddWaveData(WaveData waveData)
        {
            if (waveData != null)
            {
                _waveDataMap[waveData.WaveNumber] = waveData;
            }
        }

        /// <summary>
        /// 웨이브 데이터 조회
        /// </summary>
        public WaveData? GetWaveData(int waveNumber)
        {
            if (_waveDataMap.TryGetValue(waveNumber, out var data))
            {
                return data;
            }
            return null;
        }

        /// <summary>
        /// 다음 웨이브 시작
        /// </summary>
        public void StartNextWave()
        {
            _currentWave++;
            _isWaveActive = true;
            _waveTimer = 0f;
        }

        /// <summary>
        /// 웨이브 종료
        /// </summary>
        public void EndWave()
        {
            _isWaveActive = false;
            _waveTimer = 0f;
        }

        /// <summary>
        /// 보스 웨이브 여부 확인
        /// 매 10라운드마다 보스 등장 (10, 20, 30...)
        /// </summary>
        public bool IsBossWave(int waveNumber)
        {
            return waveNumber % 10 == 0 && waveNumber > 0;
        }

        /// <summary>
        /// 현재 웨이브가 보스 웨이브인지 확인
        /// </summary>
        public bool IsCurrentBossWave()
        {
            return IsBossWave(_currentWave);
        }

        /// <summary>
        /// 모든 웨이브 데이터 조회
        /// </summary>
        public List<WaveData> GetAllWaveData()
        {
            return _waveDataMap.Values.ToList();
        }

        /// <summary>
        /// 웨이브 준비 시작
        /// </summary>
        public void StartWavePreparation()
        {
            _isWavePreparation = true;
            _preparationTimer = 0f;
            _isWaveActive = false;
        }

        /// <summary>
        /// 웨이브 준비 시간 업데이트
        /// </summary>
        /// <param name="deltaTime">경과 시간 (초)</param>
        public void UpdateWavePreparation(float deltaTime)
        {
            if (!_isWavePreparation)
            {
                return;
            }

            _preparationTimer += deltaTime;
            if (_preparationTimer >= WavePreparationTime)
            {
                _isWavePreparation = false;
                _preparationTimer = 0f;
            }
        }

        /// <summary>
        /// 웨이브 준비 완료 여부
        /// </summary>
        public bool IsWavePreparationComplete()
        {
            return !_isWavePreparation && _preparationTimer == 0f;
        }

        /// <summary>
        /// 웨이브 준비 남은 시간 조회
        /// </summary>
        public float GetWavePreparationTimeRemaining()
        {
            if (!_isWavePreparation)
            {
                return 0f;
            }
            return Math.Max(0f, WavePreparationTime - _preparationTimer);
        }

        /// <summary>
        /// 웨이브 타이머 업데이트
        /// </summary>
        /// <param name="deltaTime">경과 시간 (초)</param>
        public void UpdateWaveTimer(float deltaTime)
        {
            if (_isWaveActive)
            {
                _waveTimer += deltaTime;
            }
        }

        /// <summary>
        /// 웨이브 남은 시간 조회
        /// </summary>
        public float GetWaveTimeRemaining()
        {
            return Math.Max(0f, WaveTimeLimit - _waveTimer);
        }

        /// <summary>
        /// 웨이브 시간 제한 초과 여부
        /// </summary>
        public bool IsWaveTimeLimitExceeded()
        {
            return _waveTimer >= WaveTimeLimit;
        }
    }
}

