using System;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 몬스터 이동 로직
    /// 웨이포인트 기반 이동 계산 (순수 C#, Unity 의존성 없음)
    /// System_Monster_Path.md 3.2 섹션의 이동 로직에 따라 구현
    /// </summary>
    public static class MonsterMovement
    {
        /// <summary>
        /// 몬스터 이동 업데이트
        /// 현재 위치에서 목표 웨이포인트를 향해 등속 운동
        /// </summary>
        /// <param name="monster">몬스터 인스턴스</param>
        /// <param name="deltaTime">경과 시간 (초)</param>
        /// <param name="waypoints">웨이포인트 좌표 배열 (길이 4)</param>
        /// <param name="speed">이동 속도 (초당 미터, 기본값: MonsterData.Speed 사용)</param>
        /// <returns>웨이포인트 도착 여부</returns>
        public static bool Update(MonsterInstance monster, float deltaTime, (float x, float z)[] waypoints, float speed)
        {
            if (waypoints == null || waypoints.Length < TrackUtils.WaypointCount)
            {
                return false;
            }

            // 현재 목표 웨이포인트 좌표
            int targetWpIndex = monster.CurrentWaypointIndex;
            if (targetWpIndex < 0 || targetWpIndex >= waypoints.Length)
            {
                targetWpIndex = 1; // 기본값: WP 1
                monster.CurrentWaypointIndex = targetWpIndex;
            }

            var target = waypoints[targetWpIndex];
            var currentPos = monster.GetPosition();

            // 목표까지의 방향 벡터 계산
            float dx = target.x - currentPos.x;
            float dz = target.z - currentPos.z;
            float distance = (float)Math.Sqrt(dx * dx + dz * dz);

            // 도착 판정 (0.1m 이내)
            if (distance <= TrackUtils.WaypointArrivalDistance)
            {
                // 웨이포인트 도착: 위치를 정확히 웨이포인트로 설정
                monster.SetPosition(target.x, target.z);

                // 다음 웨이포인트로 목표 변경
                int nextWpIndex = TrackUtils.GetNextWaypointIndex(targetWpIndex);

                // 보스 몬스터의 경우: WP 0으로 돌아오면 1바퀴 완주
                if (monster.IsBoss && nextWpIndex == 0)
                {
                    monster.LapCount++;
                    if (monster.LapCount >= 1)
                    {
                        // 1바퀴 완주: 더 이상 이동하지 않음 (Despawn 처리 필요)
                        return true; // 완주 완료 플래그
                    }
                }

                monster.CurrentWaypointIndex = nextWpIndex;
                return true; // 웨이포인트 도착
            }

            // 등속 운동: 방향 벡터 정규화 후 이동
            if (distance > 0.001f) // 0으로 나누기 방지
            {
                float moveDistance = speed * deltaTime;
                
                // 이동 거리가 목표까지의 거리보다 크면 목표 위치로 바로 이동
                if (moveDistance >= distance)
                {
                    monster.SetPosition(target.x, target.z);
                }
                else
                {
                    // 정규화된 방향 벡터
                    float dirX = dx / distance;
                    float dirZ = dz / distance;

                    // 새 위치 계산
                    float newX = currentPos.x + dirX * moveDistance;
                    float newZ = currentPos.z + dirZ * moveDistance;
                    monster.SetPosition(newX, newZ);
                }
            }

            return false; // 아직 웨이포인트 도착 안 함
        }

        /// <summary>
        /// 웨이포인트 도착 여부 확인
        /// </summary>
        /// <param name="monster">몬스터 인스턴스</param>
        /// <param name="target">목표 웨이포인트 좌표</param>
        /// <returns>도착했으면 true</returns>
        public static bool HasReachedWaypoint(MonsterInstance monster, (float x, float z) target)
        {
            var currentPos = monster.GetPosition();
            float dx = target.x - currentPos.x;
            float dz = target.z - currentPos.z;
            float distanceSqr = dx * dx + dz * dz;
            float arrivalDistanceSqr = TrackUtils.WaypointArrivalDistance * TrackUtils.WaypointArrivalDistance;

            return distanceSqr <= arrivalDistanceSqr;
        }
    }
}

