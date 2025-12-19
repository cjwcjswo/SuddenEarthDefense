using System;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 플레이어 레벨 및 경험치 관리
    /// </summary>
    public class PlayerLevel
    {
        /// <summary>현재 레벨 (최소 3, 최대 9)</summary>
        public int Level { get; private set; }

        /// <summary>현재 경험치</summary>
        public int Experience { get; private set; }

        private readonly LevelDataTable _levelDataTable;

        /// <summary>
        /// PlayerLevel 생성자
        /// </summary>
        /// <param name="levelDataTable">레벨 데이터 테이블</param>
        /// <param name="initialLevel">초기 레벨 (기본값: 3)</param>
        /// <param name="initialExperience">초기 경험치 (기본값: 0)</param>
        public PlayerLevel(LevelDataTable levelDataTable, int initialLevel = 3, int initialExperience = 0)
        {
            _levelDataTable = levelDataTable ?? throw new ArgumentNullException(nameof(levelDataTable));
            Level = initialLevel;
            Experience = initialExperience;
            ClampLevel();
        }

        /// <summary>
        /// 경험치 추가
        /// </summary>
        /// <param name="amount">추가할 경험치</param>
        /// <returns>레벨업 발생 여부</returns>
        public bool AddExperience(int amount)
        {
            if (amount <= 0)
                return false;

            Experience += amount;
            return CheckLevelUp();
        }

        /// <summary>
        /// 레벨업 체크 및 처리
        /// </summary>
        /// <returns>레벨업 발생 여부</returns>
        private bool CheckLevelUp()
        {
            bool leveledUp = false;

            while (Level < 9)
            {
                int reqXp = GetRequiredExperience(Level);
                if (reqXp <= 0) break; // Max level or error

                if (Experience >= reqXp)
                {
                    Experience -= reqXp;
                    Level++;
                    leveledUp = true;
                }
                else
                {
                    break;
                }
            }

            // 최대 레벨 도달 시 경험치 초과분 제거
            if (Level >= 9)
            {
                Experience = 0;
            }

            return leveledUp;
        }

        /// <summary>
        /// 레벨업에 필요한 경험치 조회
        /// </summary>
        /// <param name="level">현재 레벨</param>
        /// <returns>필요한 경험치</returns>
        public int GetRequiredExperience(int level)
        {
            if (level < 3 || level >= 9)
                return 0;

            return _levelDataTable.GetRequiredXp(level);
        }

        /// <summary>
        /// 레벨 설정 (테스트용)
        /// </summary>
        public void SetLevel(int level)
        {
            Level = level;
            ClampLevel();
        }

        /// <summary>
        /// 경험치 설정 (테스트용)
        /// </summary>
        public void SetExperience(int experience)
        {
            Experience = experience;
            CheckLevelUp();
        }

        private void ClampLevel()
        {
            if (Level < 3)
                Level = 3;
            else if (Level > 9)
                Level = 9;
        }
    }
}
