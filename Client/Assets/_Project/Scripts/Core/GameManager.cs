#nullable enable
using UnityEngine;
using System.Linq;
using SuddenEarthDefense.Game;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;
using SuddenEarthDefense.Common.Interfaces;
using SuddenEarthDefense.Server;

namespace SuddenEarthDefense.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private int _initialGold = 10;
        [SerializeField] private int _initialLevel = 3;

        // Data Tables
        public UnitDataTable UnitDataTable { get; private set; }
        public LevelDataTable LevelDataTable { get; private set; }
        public MonsterDataTable MonsterDataTable { get; private set; }
        public WaveDataTable WaveDataTable { get; private set; }
        public UnitSkinDataTable UnitSkinDataTable { get; private set; }

        // Server (서버 주도형 아키텍처)
        [Header("Server")]
        [SerializeField] private ServerSimulator _serverSimulator; // Inspector에서 할당 또는 자동 찾기
        public IGameServer Server { get; private set; } // 인터페이스로 접근 (싱글/멀티 모드 공통)

        // 이벤트 시스템
        private EventHandlerManager _eventHandlerManager;
        private UnitEventHandler _unitEventHandler;
        private MonsterEventHandler _monsterEventHandler;
        private GameEventHandler _gameEventHandler;
        private CombatEventHandler _combatEventHandler;

        // 클라이언트 상태 캐시 (서버 이벤트로 동기화)
        private int _cachedGold;
        private int _cachedLevel;
        private int _cachedExperience;
        private int?[] _cachedShopSlots = new int?[5];
        private bool _cachedShopLocked;
        private System.Collections.Generic.List<UnitInstance> _cachedAllUnits = new System.Collections.Generic.List<UnitInstance>();

        // Public Properties (캐시된 상태 반환)
        public int CurrentGold => _cachedGold;
        public int CurrentLevel => _cachedLevel;
        public int CurrentExperience => _cachedExperience;
        public int?[] GetShopSlots() => (int?[])_cachedShopSlots.Clone();
        public bool IsShopLocked => _cachedShopLocked;

        // Events
        public event System.Action<int> OnGoldChanged;
        public event System.Action OnShopStateChanged;
        public event System.Action OnPlayerStateChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                // DontDestroyOnLoad(gameObject); // Optional for single scene
                Initialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Initialize()
        {
            // 1. Load Data Tables
            UnitDataTable = new UnitDataTable();
            LevelDataTable = new LevelDataTable();
            MonsterDataTable = new MonsterDataTable();
            WaveDataTable = new WaveDataTable();
            UnitSkinDataTable = new UnitSkinDataTable();
            LoadDataTables();

            // 2. Server 초기화 (싱글 모드: ServerSimulator 사용)
            InitializeServer();

            // 3. 이벤트 시스템 초기화
            InitializeEventSystem();

            _cachedGold = _initialGold;
            _cachedLevel = _initialLevel;
            _cachedExperience = 0;

            Debug.Log("[GameManager] Initialized");
        }

        private void InitializeServer()
        {
            // ServerSimulator 찾기 또는 생성
            if (_serverSimulator == null)
            {
                _serverSimulator = FindFirstObjectByType<ServerSimulator>();
                if (_serverSimulator == null)
                {
                    GameObject serverObj = new GameObject("ServerSimulator");
                    _serverSimulator = serverObj.AddComponent<ServerSimulator>();
                }
            }

            // 데이터 테이블 전달
            _serverSimulator.SetDataTables(UnitDataTable, LevelDataTable, _initialLevel, 0);
            _serverSimulator.SetMonsterWaveDataTables(MonsterDataTable, WaveDataTable);
            _serverSimulator.SetGold(_initialGold);

            // 인터페이스로 접근 (나중에 실제 서버로 교체 가능)
            Server = _serverSimulator;

            Debug.Log("[GameManager] Server initialized");
        }

        private void InitializeEventSystem()
        {
            // EventHandlerManager 생성
            _eventHandlerManager = new EventHandlerManager();

            // 이벤트 핸들러 생성
            var fieldManager = FindFirstObjectByType<FieldManager>();
            var monsterManager = FindFirstObjectByType<Managers.MonsterManager>();

            _unitEventHandler = new UnitEventHandler(fieldManager);
            _monsterEventHandler = new MonsterEventHandler(monsterManager);
            _gameEventHandler = new GameEventHandler(this);
            _combatEventHandler = new CombatEventHandler();

            // 핸들러 등록
            _eventHandlerManager.RegisterHandler<PlaceUnitEvent>(_unitEventHandler.HandlePlaceUnit);
            _eventHandlerManager.RegisterHandler<RemoveUnitEvent>(_unitEventHandler.HandleRemoveUnit);
            _eventHandlerManager.RegisterHandler<MoveUnitEvent>(_unitEventHandler.HandleMoveUnit);
            _eventHandlerManager.RegisterHandler<UnitUpgradeEvent>(_unitEventHandler.HandleUnitUpgrade);

            _eventHandlerManager.RegisterHandler<MonsterSpawnEvent>(_monsterEventHandler.HandleMonsterSpawn);
            _eventHandlerManager.RegisterHandler<MonsterSyncEvent>(_monsterEventHandler.HandleMonsterSync);
            _eventHandlerManager.RegisterHandler<MonsterRemoveEvent>(_monsterEventHandler.HandleMonsterRemove);
            _eventHandlerManager.RegisterHandler<MonsterDeathEvent>(_monsterEventHandler.HandleMonsterDeath);

            _eventHandlerManager.RegisterHandler<GameStateUpdateEvent>(_gameEventHandler.HandleGameStateUpdate);
            _eventHandlerManager.RegisterHandler<PlayerStateUpdateEvent>(_gameEventHandler.HandlePlayerStateUpdate);
            _eventHandlerManager.RegisterHandler<ShopStateUpdateEvent>(_gameEventHandler.HandleShopStateUpdate);
            _eventHandlerManager.RegisterHandler<InventoryStateUpdateEvent>(_gameEventHandler.HandleInventoryStateUpdate);
            _eventHandlerManager.RegisterHandler<GameErrorEvent>(_gameEventHandler.HandleGameError);
            _eventHandlerManager.RegisterHandler<WaveStartEvent>(_gameEventHandler.HandleWaveStart);
            _eventHandlerManager.RegisterHandler<WaveEndEvent>(_gameEventHandler.HandleWaveEnd);
            _eventHandlerManager.RegisterHandler<GameOverEvent>(_gameEventHandler.HandleGameOver);

            _eventHandlerManager.RegisterHandler<UnitAttackEvent>(_combatEventHandler.HandleUnitAttack);
            _eventHandlerManager.RegisterHandler<MonsterDamageEvent>(_combatEventHandler.HandleMonsterDamage);
            _eventHandlerManager.RegisterHandler<UnitManaUpdateEvent>(_combatEventHandler.HandleUnitManaUpdate);

            // 서버 이벤트 구독
            if (Server != null)
            {
                Server.OnGameEvent += _eventHandlerManager.HandleEvent;
            }

            Debug.Log("[GameManager] Event system initialized");
        }

        private void LoadDataTables()
        {
            // Note: Ensure UnitTable.json and LevelData.json are in Assets/Resources folder
            var unitJson = Resources.Load<TextAsset>("UnitTable");
            if (unitJson != null)
            {
                UnitDataTable.LoadFromJson(unitJson.text);
                Debug.Log($"Loaded UnitTable: {UnitDataTable.GetAllUnitData().Count()} entries");
            }
            else
            {
                Debug.LogError("Failed to load UnitTable from Resources. Make sure 'UnitTable.json' is in Assets/Resources/");
            }

            var levelJson = Resources.Load<TextAsset>("LevelData");
            if (levelJson != null)
            {
                LevelDataTable.LoadFromJson(levelJson.text);
                Debug.Log("Loaded LevelData");
            }
            else
            {
                Debug.LogError("Failed to load LevelData from Resources. Make sure 'LevelData.json' is in Assets/Resources/");
            }

            var monsterJson = Resources.Load<TextAsset>("MonsterTable");
            if (monsterJson != null)
            {
                MonsterDataTable.LoadFromJson(monsterJson.text);
                Debug.Log($"Loaded MonsterTable: {MonsterDataTable.GetAllMonsterData().Count()} entries");
            }
            else
            {
                Debug.LogError("Failed to load MonsterTable from Resources. Make sure 'MonsterTable.json' is in Assets/Resources/");
            }

            var waveJson = Resources.Load<TextAsset>("WaveTable");
            if (waveJson != null)
            {
                WaveDataTable.LoadFromJson(waveJson.text);
                Debug.Log($"Loaded WaveTable: {WaveDataTable.GetAllWaveData().Count()} entries");
            }
            else
            {
                Debug.LogError("Failed to load WaveTable from Resources. Make sure 'WaveTable.json' is in Assets/Resources/");
            }

            var skinJson = Resources.Load<TextAsset>("UnitSkinTable");
            if (skinJson != null)
            {
                UnitSkinDataTable.LoadFromJson(skinJson.text);
                Debug.Log($"Loaded UnitSkinDataTable: {UnitSkinDataTable.GetAllUnitVisualData().Count()} entries");
            }
            else
            {
                Debug.LogWarning("Failed to load UnitSkinTable from Resources. Make sure 'UnitSkinTable.json' is in Assets/Resources/");
            }
        }

        /// <summary>
        /// 유닛 조회 (캐시된 인벤토리 상태에서)
        /// </summary>
        public UnitInstance? GetUnitByGridIndex(int gridIndex)
        {
            return _cachedAllUnits.FirstOrDefault(u => u.GridIndex == gridIndex);
        }

        /// <summary>
        /// 유닛 조회 (인스턴스 ID로)
        /// </summary>
        public UnitInstance? GetUnitByInstanceId(long instanceId)
        {
            return _cachedAllUnits.FirstOrDefault(u => u.InstanceID == instanceId);
        }

        /// <summary>
        /// 유닛 소유 여부 확인
        /// </summary>
        public bool IsUnitOwned(int unitDataId)
        {
            return _cachedAllUnits.Any(u => u.DataID == unitDataId);
        }

        /// <summary>
        /// 대기석 유닛 조회
        /// </summary>
        public UnitInstance? GetBenchUnit(int benchIndex)
        {
            return _cachedAllUnits.FirstOrDefault(u => u.BenchIndex == benchIndex);
        }

        /// <summary>
        /// 상태 업데이트 메서드 (이벤트 핸들러에서 호출)
        /// </summary>
        internal void UpdateShopState(int?[] shopSlots, bool isLocked)
        {
            _cachedShopSlots = (int?[])shopSlots.Clone();
            _cachedShopLocked = isLocked;
            OnShopStateChanged?.Invoke();
        }

        internal void UpdatePlayerState(int gold, int level, int experience)
        {
            bool goldChanged = _cachedGold != gold;
            _cachedGold = gold;
            _cachedLevel = level;
            _cachedExperience = experience;
            
            if (goldChanged)
            {
                OnGoldChanged?.Invoke(_cachedGold);
            }
            OnPlayerStateChanged?.Invoke();
        }

        internal void UpdateInventoryState(System.Collections.Generic.List<UnitInstance> allUnits)
        {
            _cachedAllUnits = new System.Collections.Generic.List<UnitInstance>(allUnits);
        }

        /// <summary>
        /// 활성 몬스터 수 조회
        /// </summary>
        public int GetActiveMonsterCount()
        {
            if (Server is ServerSimulator serverSim)
            {
                return serverSim.MonsterSpawner.GetActiveMonsterCount();
            }
            return 0;
        }

        private void OnDestroy()
        {
            // 이벤트 구독 해제
            if (Server != null)
            {
                Server.OnGameEvent -= _eventHandlerManager.HandleEvent;
            }

            if (_eventHandlerManager != null)
            {
                _eventHandlerManager.Clear();
            }
        }
    }
}

