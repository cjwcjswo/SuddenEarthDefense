using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 몬스터 사망 처리 관리자
    /// 몬스터 사망 시 보상 계산 및 처리
    /// </summary>
    public class MonsterDeathManager
    {
        /// <summary>
        /// 몬스터 사망 처리
        /// </summary>
        /// <param name="monster">사망한 몬스터 인스턴스</param>
        /// <param name="monsterData">몬스터 데이터</param>
        /// <param name="spawner">MonsterSpawner (몬스터 제거용)</param>
        /// <returns>골드 보상</returns>
        public int ProcessMonsterDeath(MonsterInstance monster, MonsterData monsterData, MonsterSpawner spawner)
        {
            if (monster == null || monsterData == null || spawner == null)
            {
                return 0;
            }

            // 몬스터 제거
            spawner.RemoveMonster(monster);

            // 골드 보상 반환
            return monsterData.GoldReward;
        }
    }
}

