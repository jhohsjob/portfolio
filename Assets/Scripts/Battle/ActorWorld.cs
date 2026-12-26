using System;
using System.Collections.Generic;
using UnityEngine;


public class ActorWorld : MonoBehaviour
{
    public sealed class Deps
    {
        public IBattleState battleState;

        public Transform actorContainer;
        public Transform enemyTarget;
        public Func<Vector3> getSpawnPosition;
        public Func<Bounds> getMapBounds;

        public Stage stage;
        public MonsterCatalog monsterCatalog;
        public DropItemCatalog dropItemCatalog;
    }

    private struct PendingBoss
    {
        public int roleId;
        public float timer;
    }


    private Deps _deps;

    private ActorSpawner _actorSpawner;
    private EnemySpawner _enemySpawner;
    private DropItemSpawner _dropItemSpawner;
    private MapLevelManager _mapLevelManager;
    private readonly EnemySeparation _separation = new();

    public IActorSpawner actorSpawner => _actorSpawner;

    private MapLevel _mapLevel;

    private readonly List<PendingBoss> _pendingBosses = new();

    public void Init(Deps deps)
    {
        _deps = deps;

        _actorSpawner = new GameObject("ActorSpawner").AddComponent<ActorSpawner>();
        _enemySpawner = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
        _dropItemSpawner = new GameObject("DropItemSpawner").AddComponent<DropItemSpawner>();
        _mapLevelManager = new GameObject("MapLevelManager").AddComponent<MapLevelManager>();

        Bind();

        _actorSpawner.transform.SetParent(transform);
        _enemySpawner.transform.SetParent(transform);
        _dropItemSpawner.transform.SetParent(transform);
        _mapLevelManager.transform.SetParent(transform);

        _actorSpawner.Init(deps.actorContainer);
        _enemySpawner.Init(deps.getSpawnPosition, deps.enemyTarget, _actorSpawner, deps.monsterCatalog);
        _dropItemSpawner.Init(_actorSpawner, deps.dropItemCatalog);
        _mapLevelManager.Init(deps.battleState, deps.stage);

        transform.position = new Vector3(-1000f, -1000f, -1000f);
    }

    /// <summary> BattleContext가 만들어진 뒤 BattleSession이 호출한다. 몬스터 스킬이 전투 환경을 쓴다. </summary>
    public void SetEnvironment(IBattleEnvironment env)
    {
        _enemySpawner.SetEnvironment(env);
    }

    private void Update()
    {
        UpdatePendingBosses();
    }

    // 이동(Update)이 모두 끝난 뒤 겹침을 보정한다
    private void LateUpdate()
    {
        if (_deps == null)
        {
            return;
        }

        _separation.Tick(_enemySpawner.enemies, _deps.enemyTarget, _deps.getMapBounds(), Time.deltaTime);
    }

    private void Bind()
    {
        _mapLevelManager.OnSpawn += HandleSpawn;
        _mapLevelManager.OnLevelChanged += HandleLevelChanged;
    }

    public Transform GetNearestEnemy(Vector3 origin, Vector3 forward, float searchRadius, float searchAngle)
    {
        return _enemySpawner.GetNearestEnemy(origin, forward, searchRadius, searchAngle);
    }

    public void GetEnemiesInRadius(Vector3 origin, float radius, List<Enemy> result)
    {
        _enemySpawner.GetEnemiesInRadius(origin, radius, result);
    }

    public int GetNextActorID(int roleId)
    {
        return _actorSpawner.GetNextID(roleId);
    }

    public int GetNextOrderInLayer(RoleType roleType)
    {
        return _actorSpawner.GetNextOrderInLayer(roleType);
    }

    public Transform GetMapOriginal()
    {
        return _mapLevelManager.mapOriginal;
    }

    private void HandleSpawn(int count)
    {
        if (_deps.battleState.IsRunning() == false)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            var enemy = _enemySpawner.Spawn(HandleEnemyReturn);
            enemy?.SetElementMark(_dropItemSpawner.GetDominantElement(_mapLevel.level, enemy.roleId));
        }
    }

    private void HandleLevelChanged(MapLevel level)
    {
        _mapLevel = level;

        _enemySpawner.SetSpawnList(level);
        _dropItemSpawner.SetSpawnList(level);
        Preload(level);
        ScheduleBosses(level);
    }

    private void Preload(MapLevel mapLevel)
    {
        foreach (var spawnInfo in mapLevel.spawnInfos)
        {
            var monster = _deps.monsterCatalog.GetMonsterById(spawnInfo.roleId);
            _actorSpawner.InitPool(monster);

            foreach (var dropItemRoleId in spawnInfo.dropItemRoleIds)
            {
                var dropItem = _deps.dropItemCatalog.GetDropItemById(dropItemRoleId);
                _actorSpawner.InitPool(dropItem);
            }
        }

        foreach (var boss in mapLevel.bossSpawns)
        {
            _actorSpawner.InitPool(_deps.monsterCatalog.GetMonsterById(boss.roleId));
        }
    }

    #region Boss

    private void ScheduleBosses(MapLevel level)
    {
        foreach (var boss in level.bossSpawns)
        {
            _pendingBosses.Add(new PendingBoss { roleId = boss.roleId, timer = boss.delay });
        }
    }

    // 전투가 진행 중일 때만 시간이 흐른다 (일시정지, 종료 중에는 멈춤)
    private void UpdatePendingBosses()
    {
        if (_pendingBosses.Count == 0 || _deps == null || _deps.battleState.IsRunning() == false)
        {
            return;
        }

        for (int i = _pendingBosses.Count - 1; i >= 0; i--)
        {
            var pending = _pendingBosses[i];
            pending.timer -= Time.deltaTime;

            if (pending.timer <= 0f)
            {
                _pendingBosses.RemoveAt(i);
                var boss = _enemySpawner.Spawn(pending.roleId, HandleEnemyReturn);
                if (boss != null && boss.grade == MonsterGrade.Boss)
                {
                    EventHelper.Send(EventName.BossSpawned, this, boss);
                }
            }
            else
            {
                _pendingBosses[i] = pending;
            }
        }
    }

    #endregion

    private void HandleEnemyReturn(ActorBase actorBase)
    {
        if (actorBase is not Enemy enemy)
        {
            return;
        }

        _dropItemSpawner.Spawn(_mapLevel.level, enemy, HandleDropItemReturn);

        _enemySpawner.Return(enemy);
    }

    private void HandleDropItemReturn(ActorBase actorBase)
    {
        if (actorBase is ActorDIGold gold)
        {
            _dropItemSpawner.Return(gold);
        }
        else if (actorBase is ActorDIElement element)
        {
            _dropItemSpawner.Return(element);
        }
    }
}
