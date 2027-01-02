using System;
using System.Collections.Generic;
using UnityEngine;


public class EnemySpawner : MonoBehaviour
{
    private Func<Vector3> _getRandomPos;
    private Transform _enemyTarget;
    private IActorSpawner _actorSpawner;

    private MonsterCatalog _monsterCatalog;
    private IBattleEnvironment _env;

    private List<int> _spawnRoleId = new List<int>();
    private List<int> _spawnRoleRate = new List<int>();

    private List<Enemy> _enemyList = new List<Enemy>();
    public IReadOnlyList<Enemy> enemies => _enemyList;

    private int _totalSpawnRate;
    private SpawnDefinition _spawnDefinition;

    private int _dieCount = 0;
    public int dieCount => _dieCount;

    public void Init(Func<Vector3> getRandomPos, Transform enemyTarget, IActorSpawner actorSpawner, MonsterCatalog monsterCatalog)
    {
        _getRandomPos = getRandomPos;
        _enemyTarget = enemyTarget;
        _actorSpawner = actorSpawner;

        _monsterCatalog = monsterCatalog;
    }

    /// <summary> BattleContext가 만들어진 뒤 BattleSession이 주입한다 </summary>
    public void SetEnvironment(IBattleEnvironment env)
    {
        _env = env;
    }

    public void SetSpawnList(SpawnDefinition spawnDefinition)
    {
        _spawnDefinition = spawnDefinition;
        _spawnRoleId.Clear();
        _spawnRoleRate.Clear();

        _totalSpawnRate = 0;

        if (spawnDefinition == null)
        {
            return;
        }

        foreach (var entry in spawnDefinition.enemyEntries)
        {
            if (entry.monster == null)
            {
                continue;
            }

            _spawnRoleId.Add(entry.id);
            _spawnRoleRate.Add(entry.spawnRate);

            _totalSpawnRate += entry.spawnRate;
        }
    }

    public Enemy Spawn(Action<ActorBase> onDied)
    {
        return Spawn(GetSpawnRoleId(), onDied);
    }

    /// <summary> 지정한 몬스터 ID로 스폰한다 (보스 등) </summary>
    public Enemy Spawn(int roleId, Action<ActorBase> onDied)
    {
        var role = _monsterCatalog.GetMonsterById(roleId);
        if (role == null)
        {
            Debug.LogWarning($"Monster not found: {roleId}");
            return null;
        }

        var position = _getRandomPos();

        var enemy = _actorSpawner.Spawn<Enemy, MonsterDefinition>(role, position);
        if (enemy == null)
        {
            return null;
        }

        if (enemy.moveBehaviour is ITargetMove targetMove)
        {
            targetMove.Setup(_enemyTarget, role.stopDistance);
        }
        enemy.SetupSkills(_env, _enemyTarget);
        enemy.SetSpawnDefinition(_spawnDefinition);
        enemy.onDied += onDied;

        _enemyList.Add(enemy);

        return enemy;
    }

    private int GetSpawnRoleId()
    {
        var rnd = UnityEngine.Random.Range(0, _totalSpawnRate);
        var id = 0;

        for (int i = 0; i < _spawnRoleId.Count; i++)
        {
            if (_spawnRoleRate[i] > rnd)
            {
                id = _spawnRoleId[i];
                break;
            }

            rnd -= _spawnRoleRate[i];
        }

        return id;
    }

    public void Return(Enemy enemy)
    {
        if (_enemyList.Contains(enemy) == false)
        {
            return;
        }

        _enemyList.Remove(enemy);

        _dieCount++;

        EventHelper.Send(EventName.EnemyDieEnd, this, enemy);
    }

    public Transform GetNearestEnemy(Vector3 origin, Vector3 forward, float searchRadius, float searchAngle)
    {
        Transform nearest = null;
        float minDist = float.MaxValue;

        foreach (var actor in _enemyList)
        {
            if (actor == null || actor.state.HasState(ActorState.Die) || IsOnScreen(actor.transform.position) == false)
            {
                continue;
            }

            Vector3 dir = actor.transform.position - origin;
            float dist = dir.sqrMagnitude;

            if (dist > searchRadius * searchRadius)
            {
                continue;
            }

            float angle = Vector3.Angle(forward, dir);
            if (angle > searchAngle * 0.5f)
            {
                continue;
            }

            if (dist < minDist)
            {
                minDist = dist;
                nearest = actor.transform;
            }
        }

        return nearest;
    }

    // 적의 중심이 카메라 화면 안에 있는지
    private static bool IsOnScreen(Vector3 position)
    {
        return GeometryUtility.TestPlanesAABB(CameraFrustum.planes, new Bounds(position, Vector3.one * 0.1f));
    }

    public void GetEnemiesInRadius(Vector3 origin, float radius, List<Enemy> result)
    {
        result.Clear();

        float sqr = radius * radius;
        foreach (var enemy in _enemyList)
        {
            if (enemy == null || enemy.state.HasState(ActorState.Die))
            {
                continue;
            }

            if ((enemy.transform.position - origin).sqrMagnitude <= sqr)
            {
                result.Add(enemy);
            }
        }
    }
}
