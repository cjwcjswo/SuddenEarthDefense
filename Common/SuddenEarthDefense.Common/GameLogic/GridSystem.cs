using System;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 필드 그리드 시스템
    /// 4x6 필드 그리드 데이터 관리 및 배치 검증 로직
    /// 서버에서 필드 상태를 관리하는 핵심 시스템
    /// </summary>
    public class GridSystem
    {
        private UnitInstance?[,] _grid; // 4x6 배열

        /// <summary>
        /// GridSystem 생성자
        /// </summary>
        public GridSystem()
        {
            _grid = new UnitInstance?[RectGridUtils.Rows, RectGridUtils.Cols];
        }

        /// <summary>
        /// 해당 위치에 유닛을 배치할 수 있는지 확인
        /// </summary>
        /// <param name="row">행 인덱스 (0~3)</param>
        /// <param name="col">열 인덱스 (0~5)</param>
        /// <returns>배치 가능하면 true</returns>
        public bool CanPlaceUnit(int row, int col)
        {
            if (row < 0 || row >= RectGridUtils.Rows || col < 0 || col >= RectGridUtils.Cols)
            {
                return false;
            }

            return _grid[row, col] == null;
        }

        /// <summary>
        /// 그리드 인덱스로 배치 가능 여부 확인
        /// </summary>
        /// <param name="gridIndex">그리드 인덱스 (0~23)</param>
        /// <returns>배치 가능하면 true</returns>
        public bool CanPlaceUnit(int gridIndex)
        {
            var (row, col) = RectGridUtils.GetRowCol(gridIndex);
            if (row < 0 || col < 0)
            {
                return false;
            }

            return CanPlaceUnit(row, col);
        }

        /// <summary>
        /// 유닛 배치
        /// </summary>
        /// <param name="unit">유닛 인스턴스</param>
        /// <param name="row">행 인덱스 (0~3)</param>
        /// <param name="col">열 인덱스 (0~5)</param>
        /// <returns>배치 성공하면 true</returns>
        public bool PlaceUnit(UnitInstance unit, int row, int col)
        {
            if (!CanPlaceUnit(row, col))
            {
                return false;
            }

            _grid[row, col] = unit;
            unit.GridIndex = RectGridUtils.GetGridIndex(row, col);
            unit.BenchIndex = -1; // 필드에 배치되면 대기석 인덱스 제거

            return true;
        }

        /// <summary>
        /// 그리드 인덱스로 유닛 배치
        /// </summary>
        /// <param name="unit">유닛 인스턴스</param>
        /// <param name="gridIndex">그리드 인덱스 (0~23)</param>
        /// <returns>배치 성공하면 true</returns>
        public bool PlaceUnit(UnitInstance unit, int gridIndex)
        {
            var (row, col) = RectGridUtils.GetRowCol(gridIndex);
            if (row < 0 || col < 0)
            {
                return false;
            }

            return PlaceUnit(unit, row, col);
        }

        /// <summary>
        /// 해당 위치의 유닛 조회
        /// </summary>
        /// <param name="row">행 인덱스 (0~3)</param>
        /// <param name="col">열 인덱스 (0~5)</param>
        /// <returns>유닛 인스턴스, 없으면 null</returns>
        public UnitInstance? GetUnit(int row, int col)
        {
            if (row < 0 || row >= RectGridUtils.Rows || col < 0 || col >= RectGridUtils.Cols)
            {
                return null;
            }

            return _grid[row, col];
        }

        /// <summary>
        /// 그리드 인덱스로 유닛 조회
        /// </summary>
        /// <param name="gridIndex">그리드 인덱스 (0~23)</param>
        /// <returns>유닛 인스턴스, 없으면 null</returns>
        public UnitInstance? GetUnit(int gridIndex)
        {
            var (row, col) = RectGridUtils.GetRowCol(gridIndex);
            if (row < 0 || col < 0)
            {
                return null;
            }

            return GetUnit(row, col);
        }

        /// <summary>
        /// 유닛 제거
        /// </summary>
        /// <param name="row">행 인덱스 (0~3)</param>
        /// <param name="col">열 인덱스 (0~5)</param>
        /// <returns>제거된 유닛, 없으면 null</returns>
        public UnitInstance? RemoveUnit(int row, int col)
        {
            if (row < 0 || row >= RectGridUtils.Rows || col < 0 || col >= RectGridUtils.Cols)
            {
                return null;
            }

            var unit = _grid[row, col];
            if (unit != null)
            {
                _grid[row, col] = null;
                unit.GridIndex = -1; // 필드에서 제거
            }

            return unit;
        }

        /// <summary>
        /// 그리드 인덱스로 유닛 제거
        /// </summary>
        /// <param name="gridIndex">그리드 인덱스 (0~23)</param>
        /// <returns>제거된 유닛, 없으면 null</returns>
        public UnitInstance? RemoveUnit(int gridIndex)
        {
            var (row, col) = RectGridUtils.GetRowCol(gridIndex);
            if (row < 0 || col < 0)
            {
                return null;
            }

            return RemoveUnit(row, col);
        }

        /// <summary>
        /// 유닛 이동 (필드 내 이동)
        /// </summary>
        /// <param name="fromGridIndex">출발 그리드 인덱스</param>
        /// <param name="toGridIndex">도착 그리드 인덱스</param>
        /// <returns>이동 성공하면 true</returns>
        public bool MoveUnit(int fromGridIndex, int toGridIndex)
        {
            var unit = GetUnit(fromGridIndex);
            if (unit == null)
            {
                return false;
            }

            if (!CanPlaceUnit(toGridIndex))
            {
                return false;
            }

            // 기존 위치에서 제거
            RemoveUnit(fromGridIndex);

            // 새 위치에 배치
            return PlaceUnit(unit, toGridIndex);
        }

        /// <summary>
        /// 그리드 초기화 (모든 유닛 제거)
        /// </summary>
        public void Clear()
        {
            for (int row = 0; row < RectGridUtils.Rows; row++)
            {
                for (int col = 0; col < RectGridUtils.Cols; col++)
                {
                    _grid[row, col] = null;
                }
            }
        }

        /// <summary>
        /// 빈 슬롯 개수 조회
        /// </summary>
        /// <returns>빈 슬롯 개수</returns>
        public int GetEmptySlotCount()
        {
            int count = 0;
            for (int row = 0; row < RectGridUtils.Rows; row++)
            {
                for (int col = 0; col < RectGridUtils.Cols; col++)
                {
                    if (_grid[row, col] == null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// 배치된 유닛 개수 조회
        /// </summary>
        /// <returns>배치된 유닛 개수</returns>
        public int GetPlacedUnitCount()
        {
            return RectGridUtils.TotalTiles - GetEmptySlotCount();
        }
    }
}

