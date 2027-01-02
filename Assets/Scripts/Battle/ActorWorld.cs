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

#if DEBUG_MODE
        EventHelper.AddEventListener(EventName.DebugKillAll, OnDebugKillAll);
        EventHelper.AddEventListener(EventName.DebugSpawnBoss, OnDebugSpawnBoss);
        EventHelper.AddEventListener(EventName.DebugBossHalfHp, OnDebugBossHalfHp);
        EventHelper.AddEventListener(EventName.DebugNextMapLevel, OnDebugNextMapLevel);
#endif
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
        _mapLevelManager.OnPhaseChanged += HandlePhaseChanged;
    }

    public Transform GetNearestEnemy(Vector3 origin, Vector3 forward, float searchRadius, float searchAngle)
    {
        return _enemySpawner.GetNearestEnemy(origin, forward, searchRadius, searchAngle);
    }

    public void GetEnemiesInRadius(Vector3 origin, float radius, List<Enemy> result)
    {
        _enemySpawner.GetEnemiesInRadius(origin, radius, result);
    }

    public Transform GetNearestDrop(Vector3 origin, float radius)
    {
        return _dropItemSpawner.GetNearestDrop(origin, radius);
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
            enemy?.SetElementMark(_dropItemSpawner.GetDominantElement(enemy.spawnDefinition, enemy.roleId));
        }
    }

    private void HandlePhaseChanged(MapPhase phase)
    {
        _enemySpawner.SetSpawnList(phase.spawnDefinition);
        Preload(phase);
        ScheduleBosses(phase);
    }

    private void Preload(MapPhase phase)
    {
        if (phase.spawnDefinition != null)
        {
            foreach (var entry in phase.spawnDefinition.enemyEntries)
            {
                if (entry.monster == null)
                {
                    continue;
                }

                _actorSpawner.InitPool(_deps.monsterCatalog.GetMonsterById(entry.id));

                foreach (var drop in entry.dropItemEntries)
                {
                    _actorSpawner.InitPool(_deps.dropItemCatalog.GetDropItemById(drop.id));
                }
            }
        }

        foreach (var entry in phase.bosses)
        {
            if (entry?.boss != null)
            {
                _actorSpawner.InitPool(_deps.monsterCatalog.GetMonsterById(entry.boss.Id));
            }
        }
    }

    #region Boss

    private void ScheduleBosses(MapPhase phase)
    {
        foreach (var entry in phase.bosses)
        {
            if (entry?.boss != null)
            {
                _pendingBosses.Add(new PendingBoss { roleId = entry.boss.Id, timer = entry.delay });
            }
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

        _dropItemSpawner.Spawn(enemy, HandleDropItemReturn);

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

#if DEBUG_MODE
    public int debugEnemyCount => _enemySpawner.enemies.Count;
    public string debugPhase => _mapLevelManager.debugPhase;

    private void OnDestroy()
    {
        EventHelper.RemoveEventListener(EventName.DebugKillAll, OnDebugKillAll);
        EventHelper.RemoveEventListener(EventName.DebugSpawnBoss, OnDebugSpawnBoss);
        EventHelper.RemoveEventListener(EventName.DebugBossHalfHp, OnDebugBossHalfHp);
        EventHelper.RemoveEventListener(EventName.DebugNextMapLevel, OnDebugNextMapLevel);
    }

    private void OnDebugKillAll(object sender, object data)
    {
        if (_deps.battleState.IsRunning() == false) return;

        // 죽으면 원본 목록에서 빠지므로 복사본을 순회한다
        foreach (var enemy in new List<Enemy>(_enemySpawner.enemies))
        {
            enemy.BeHit(float.MaxValue);
        }
    }

    private void OnDebugSpawnBoss(object sender, object data)
    {
        if (_deps.battleState.IsRunning() == false) return;

        foreach (var monster in _deps.monsterCatalog.list)
        {
            if (monster.grade != MonsterGrade.Boss) continue;

            _actorSpawner.InitPool(monster);
            var boss = _enemySpawner.Spawn(monster.Id, HandleEnemyReturn);
            if (boss != null)
            {
                EventHelper.Send(EventName.BossSpawned, this, boss);
            }
            return;
        }
    }

    private void OnDebugBossHalfHp(object sender, object data)
    {
        if (_deps.battleState.IsRunning() == false) return;

        foreach (var enemy in _enemySpawner.enemies)
        {
            if (enemy.grade != MonsterGrade.Boss) continue;

            var hp = enemy.GetHpData();
            float damage = hp.remainHp - hp.maxHp * 0.49f;
            if (damage > 0f) enemy.BeHit(damage);
        }
    }

    private void OnDebugNextMapLevel(object sender, object data)
    {
        if (_deps.battleState.IsRunning()) _mapLevelManager.DebugNextLevel();
    }
#endif
}
