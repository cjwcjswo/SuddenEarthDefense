using System;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// Track 및 웨이포인트 계산 유틸리티 클래스
    /// System_Monster_Path.md의 Track 시스템에 맞춰 구현
    /// </summary>
    public static class TrackUtils
    {
        /// <summary>
        /// 웨이포인트 개수
        /// </summary>
        public const int WaypointCount = 4;

        /// <summary>
        /// 웨이포인트 도착 판정 거리 (미터)
        /// </summary>
        public const float WaypointArrivalDistance = 0.1f;

        /// <summary>
        /// 웨이포인트 좌표 계산
        /// 필드의 좌측 하단(Row 0, Col 0)을 기준점 (0, 0, 0)으로 가정
        /// System_Monster_Path.md 5.2 섹션의 좌표 정의에 따라 구현
        /// </summary>
        /// <param name="wpIndex">웨이포인트 인덱스 (0~3)</param>
        /// <returns>(x, z) 월드 좌표 튜플</returns>
        public static (float x, float z) GetWaypoint(int wpIndex)
        {
            // 필드 크기 계산
            float fieldWidth = RectGridUtils.Cols * RectGridUtils.CellSize; // 6 * 2.0 = 12.0
            float fieldHeight = RectGridUtils.Rows * RectGridUtils.CellSize; // 4 * 2.0 = 8.0

            // 필드 좌측 하단 기준 (0, 0)
            // 필드 우측 상단 = (fieldWidth, fieldHeight) = (12.0, 8.0)

            switch (wpIndex)
            {
                case 0: // WP 0 (7시 방향) - 좌측 하단 모서리
                    // 필드(0,0)보다 왼쪽(-1), 아래(-1)
                    return (-RectGridUtils.CellSize, -RectGridUtils.CellSize); // (-2.0, -2.0)

                case 1: // WP 1 (10시 방향) - 좌측 상단 모서리
                    // 필드 Row 3(6.0)보다 위쪽(+1)
                    return (-RectGridUtils.CellSize, fieldHeight); // (-2.0, 8.0)

                case 2: // WP 2 (1시 방향) - 우측 상단 모서리
                    // 필드 Col 5(10.0)보다 오른쪽(+1)
                    return (fieldWidth, fieldHeight); // (12.0, 8.0)

                case 3: // WP 3 (5시 방향) - 우측 하단 모서리
                    // 필드 Row 0보다 아래쪽(-1)
                    return (fieldWidth, -RectGridUtils.CellSize); // (12.0, -2.0)

                default:
                    // 잘못된 인덱스는 WP 0 반환
                    return (-RectGridUtils.CellSize, -RectGridUtils.CellSize);
            }
        }

        /// <summary>
        /// 모든 웨이포인트 좌표를 배열로 반환
        /// </summary>
        /// <returns>웨이포인트 좌표 배열 (길이 4)</returns>
        public static (float x, float z)[] GetAllWaypoints()
        {
            (float x, float z)[] waypoints = new (float x, float z)[WaypointCount];
            for (int i = 0; i < WaypointCount; i++)
            {
                waypoints[i] = GetWaypoint(i);
            }
            return waypoints;
        }

        /// <summary>
        /// Track 타일 좌표 계산
        /// Track은 필드 외곽을 감싸는 형태: Row -1 ~ 4, Col -1 ~ 6
        /// System_Monster_Path.md 5.1 섹션의 Track 범위 정의에 따라 구현
        /// </summary>
        /// <param name="trackRow">Track 행 인덱스 (-1 ~ 4)</param>
        /// <param name="trackCol">Track 열 인덱스 (-1 ~ 6)</param>
        /// <returns>(x, z) 월드 좌표 튜플</returns>
        public static (float x, float z) GetTrackPosition(int trackRow, int trackCol)
        {
            // Track 좌표를 필드 좌표계로 변환
            // Track Row -1 = 필드 Row -1 = -2.0
            // Track Col -1 = 필드 Col -1 = -2.0
            float x = trackCol * RectGridUtils.CellSize;
            float z = trackRow * RectGridUtils.CellSize;

            return (x, z);
        }

        /// <summary>
        /// Track 타일이 유효한 범위 내에 있는지 확인
        /// </summary>
        /// <param name="trackRow">Track 행 인덱스</param>
        /// <param name="trackCol">Track 열 인덱스</param>
        /// <returns>유효하면 true</returns>
        public static bool IsValidTrackPosition(int trackRow, int trackCol)
        {
            // Track 범위: Row -1 ~ 4, Col -1 ~ 6
            // 단, 필드 내부(Row 0~3, Col 0~5)는 제외
            if (trackRow >= 0 && trackRow < RectGridUtils.Rows &&
                trackCol >= 0 && trackCol < RectGridUtils.Cols)
            {
                return false; // 필드 내부는 Track이 아님
            }

            return trackRow >= -1 && trackRow <= 4 && trackCol >= -1 && trackCol <= 6;
        }

        /// <summary>
        /// 다음 웨이포인트 인덱스 계산 (시계 방향 순환)
        /// </summary>
        /// <param name="currentWpIndex">현재 웨이포인트 인덱스 (0~3)</param>
        /// <returns>다음 웨이포인트 인덱스</returns>
        public static int GetNextWaypointIndex(int currentWpIndex)
        {
            int next = currentWpIndex + 1;
            if (next >= WaypointCount)
            {
                next = 0; // WP 3 다음은 WP 0 (순환)
            }
            return next;
        }
    }
}

