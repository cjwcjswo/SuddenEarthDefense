using System;
using System.Collections.Generic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 게임 이벤트 기본 인터페이스
    /// 서버에서 클라이언트로 전송되는 모든 이벤트는 이 인터페이스를 구현
    /// </summary>
    public interface IGameEvent { }

    /// <summary>
    /// 몬스터 스폰 이벤트
    /// </summary>
    public class MonsterSpawnEvent : IGameEvent
    {
        public MonsterInstance? Monster { get; set; }
    }

    /// <summary>
    /// 몬스터 동기화 이벤트 (위치 업데이트)
    /// 서버 틱마다 또는 웨이포인트 도착 시 발행
    /// </summary>
    public class MonsterSyncEvent : IGameEvent
    {
        public long MonsterInstanceId { get; set; }
        public float PositionX { get; set; }
        public float PositionZ { get; set; }
        public int WaypointIndex { get; set; }
    }

    /// <summary>
    /// 몬스터 제거 이벤트 (사망 또는 Despawn)
    /// </summary>
    public class MonsterRemoveEvent : IGameEvent
    {
        public long MonsterInstanceId { get; set; }
    }

    /// <summary>
    /// 몬스터 사망 이벤트 (골드 보상 정보 포함)
    /// </summary>
    public class MonsterDeathEvent : IGameEvent
    {
        public long MonsterInstanceId { get; set; }
        public int GoldReward { get; set; }
        public bool IsBoss { get; set; }
    }

    /// <summary>
    /// 유닛 배치 이벤트
    /// </summary>
    public class PlaceUnitEvent : IGameEvent
    {
        public UnitInstance? Unit { get; set; }
        public int GridIndex { get; set; }
    }

    /// <summary>
    /// 유닛 제거 이벤트
    /// </summary>
    public class RemoveUnitEvent : IGameEvent
    {
        public long UnitInstanceId { get; set; }
        public int GridIndex { get; set; }
    }

    /// <summary>
    /// 유닛 이동 이벤트 (필드 내 이동 또는 대기석 ↔ 필드 이동)
    /// </summary>
    public class MoveUnitEvent : IGameEvent
    {
        public long UnitInstanceId { get; set; }
        public int FromGridIndex { get; set; }
        public int ToGridIndex { get; set; }
    }

    /// <summary>
    /// 유닛 업그레이드 이벤트 (합성 완료)
    /// </summary>
    public class UnitUpgradeEvent : IGameEvent
    {
        public UnitInstance? UpgradedUnit { get; set; }
        public int NewStarLevel { get; set; }
    }

    /// <summary>
    /// 게임 상태 업데이트 이벤트 (골드, 레벨 등)
    /// </summary>
    public class GameStateUpdateEvent : IGameEvent
    {
        public int Gold { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
    }

    /// <summary>
    /// 웨이브 시작 이벤트
    /// </summary>
    public class WaveStartEvent : IGameEvent
    {
        public int WaveNumber { get; set; }
    }

    /// <summary>
    /// 웨이브 종료 이벤트
    /// </summary>
    public class WaveEndEvent : IGameEvent
    {
        public int WaveNumber { get; set; }
    }

    /// <summary>
    /// 게임 오버 이벤트 (오버플로우 등)
    /// </summary>
    public class GameOverEvent : IGameEvent
    {
        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>
    /// 상점 상태 업데이트 이벤트
    /// </summary>
    public class ShopStateUpdateEvent : IGameEvent
    {
        public int?[]? ShopSlots { get; set; } // 5개 슬롯
        public bool IsLocked { get; set; }
    }

    /// <summary>
    /// 플레이어 상태 업데이트 이벤트 (골드, 레벨, 경험치)
    /// </summary>
    public class PlayerStateUpdateEvent : IGameEvent
    {
        public int Gold { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
    }

    /// <summary>
    /// 대기석 상태 업데이트 이벤트 (필요시)
    /// </summary>
    public class BenchStateUpdateEvent : IGameEvent
    {
        public List<UnitInstance>? BenchUnits { get; set; }
    }

    /// <summary>
    /// 인벤토리 상태 업데이트 이벤트 (필요시)
    /// </summary>
    public class InventoryStateUpdateEvent : IGameEvent
    {
        public List<UnitInstance>? AllUnits { get; set; }
    }

    /// <summary>
    /// 게임 에러 이벤트 (서버 검증 실패 등)
    /// </summary>
    public class GameErrorEvent : IGameEvent
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty; // 어떤 Request에서 발생했는지
    }

    /// <summary>
    /// 유닛 공격 이벤트
    /// 서버에서 유닛이 공격을 실행할 때 발행
    /// </summary>
    public class UnitAttackEvent : IGameEvent
    {
        public long UnitInstanceId { get; set; }
        public long TargetMonsterId { get; set; }
        public float Damage { get; set; }
        public bool IsCritical { get; set; }
        public bool IsSkill { get; set; }
    }

    /// <summary>
    /// 유닛 마나 업데이트 이벤트
    /// 유닛의 마나가 변경될 때 발행 (충전, 소모)
    /// </summary>
    public class UnitManaUpdateEvent : IGameEvent
    {
        public long UnitInstanceId { get; set; }
        public int CurrentMana { get; set; }
        public int MaxMana { get; set; }
    }

    /// <summary>
    /// 몬스터 데미지 이벤트
    /// 몬스터가 데미지를 받을 때 발행
    /// </summary>
    public class MonsterDamageEvent : IGameEvent
    {
        public long MonsterInstanceId { get; set; }
        public float Damage { get; set; }
        public float RemainingHP { get; set; }
    }
}

