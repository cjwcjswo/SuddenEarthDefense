using System;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 직사각형 그리드 유틸리티 클래스
    /// System_Field.md의 4행 6열 직사각형 그리드 구조에 맞춰 구현
    /// </summary>
    public static class RectGridUtils
    {
        public const int Rows = 4;
        public const int Cols = 6;
        public const int TotalTiles = Rows * Cols; // 24

        /// <summary>
        /// 셀 크기 (Unity Unit)
        /// System_Field_Unit_Size.md에 정의된 표준: 2.0m
        /// 모든 셀은 이 간격으로 정렬됩니다.
        /// </summary>
        public const float CellSize = 2.0f;

        /// <summary>
        /// Track 행 범위
        /// System_Monster_Path.md에 정의: Track은 필드 외곽을 감싸는 형태
        /// Track Row 범위: -1 ~ 4 (필드 Row 0~3 외곽)
        /// </summary>
        public const int TrackMinRow = -1;
        public const int TrackMaxRow = 4;

        /// <summary>
        /// Track 열 범위
        /// System_Monster_Path.md에 정의: Track은 필드 외곽을 감싸는 형태
        /// Track Col 범위: -1 ~ 6 (필드 Col 0~5 외곽)
        /// </summary>
        public const int TrackMinCol = -1;
        public const int TrackMaxCol = 6;

        /// <summary>
        /// (row, col) 좌표를 그리드 인덱스로 변환
        /// </summary>
        /// <param name="row">행 인덱스 (0~3)</param>
        /// <param name="col">열 인덱스 (0~5)</param>
        /// <returns>그리드 인덱스 (0~23), 범위를 벗어나면 -1</returns>
        public static int GetGridIndex(int row, int col)
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Cols)
                return -1;
            
            return row * Cols + col;
        }

        /// <summary>
        /// 그리드 인덱스를 (row, col) 좌표로 변환
        /// </summary>
        /// <param name="gridIndex">그리드 인덱스 (0~23)</param>
        /// <returns>(row, col) 튜플, 범위를 벗어나면 (-1, -1)</returns>
        public static (int row, int col) GetRowCol(int gridIndex)
        {
            if (gridIndex < 0 || gridIndex >= TotalTiles)
                return (-1, -1);
            
            int row = gridIndex / Cols;
            int col = gridIndex % Cols;
            return (row, col);
        }

        /// <summary>
        /// 직사각형 그리드의 (row, col) 좌표를 월드 좌표로 변환
        /// System_Field.md의 공식에 따라 구현: 오프셋 없이 직각 좌표계
        /// </summary>
        /// <param name="row">행 인덱스 (0~3)</param>
        /// <param name="col">열 인덱스 (0~5)</param>
        /// <param name="tileSize">타일 크기 (기본값: CellSize = 2.0f)</param>
        /// <returns>(x, z) 월드 좌표 튜플</returns>
        public static (float x, float z) GetWorldPosition(int row, int col, float tileSize = CellSize)
        {
            // 직사각형 그리드: 오프셋 없이 단순 계산
            // x = col * tileSize
            // z = row * tileSize
            float x = col * tileSize;
            float z = row * tileSize;
            
            return (x, z);
        }

        /// <summary>
        /// 대기석 슬롯의 월드 좌표 계산
        /// System_Bench.md의 공식에 따라 구현: Linear 배치 (1열 9행)
        /// </summary>
        /// <param name="slotIndex">슬롯 인덱스 (0~8)</param>
        /// <param name="slotSpacing">슬롯 간 간격 (기본값: CellSize = 2.0f)</param>
        /// <param name="benchOriginX">대기석 원점 X 좌표 (기본값: 0f)</param>
        /// <param name="benchOriginZ">대기석 원점 Z 좌표 (기본값: 0f)</param>
        /// <returns>(x, z) 월드 좌표 튜플</returns>
        public static (float x, float z) GetBenchPosition(int slotIndex, float slotSpacing = CellSize, float benchOriginX = 0f, float benchOriginZ = 0f)
        {
            if (slotIndex < 0 || slotIndex >= 9)
            {
                return (benchOriginX, benchOriginZ);
            }

            // System_Bench.md 공식: Linear 배치, 중앙 정렬
            // startX = -((9 * slotSpacing) / 2.0f) + (slotSpacing / 2.0f)
            float startX = -((9 * slotSpacing) / 2.0f) + (slotSpacing / 2.0f);
            float x = benchOriginX + startX + (slotIndex * slotSpacing);
            float z = benchOriginZ;
            
            return (x, z);
        }

        /// <summary>
        /// 사거리 내 적인지 판정 (유클리드 거리 기반)
        /// System_Field_Unit_Size.md의 공식에 따라 구현
        /// </summary>
        /// <param name="attackerPos">공격자 월드 위치 (x, z)</param>
        /// <param name="targetPos">타겟 월드 위치 (x, z)</param>
        /// <param name="attackRange">공격 사거리 (그리드 단위)</param>
        /// <returns>사거리 내에 있으면 true</returns>
        public static bool IsInAttackRange((float x, float z) attackerPos, (float x, float z) targetPos, int attackRange)
        {
            // 유클리드 거리 계산 (제곱근 없이 제곱값으로 비교 - 성능 최적화)
            float dx = targetPos.x - attackerPos.x;
            float dz = targetPos.z - attackerPos.z;
            float distanceSqr = (dx * dx) + (dz * dz);
            
            // 실제 월드 거리 = AttackRange * CellSize
            float rangeReal = attackRange * CellSize;
            
            // 근접(1칸)일 경우 대각선 등을 고려하여 보정값 추가
            // 근접 사거리(1)를 2.0m가 아닌 2.5m로 잡는 이유는, 대각선에 있는 적이나 미세한 위치 오차를 커버하기 위함
            if (attackRange == 1)
            {
                rangeReal += (CellSize * 0.5f); // +1.0m = 총 2.5m
            }
            
            return distanceSqr <= (rangeReal * rangeReal);
        }
    }
}

