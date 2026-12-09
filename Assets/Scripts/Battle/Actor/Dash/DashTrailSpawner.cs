using System;
using UnityEngine;


/// <summary>
/// 대시 시작 시 지정된 GroundZone 투사체를 출발 위치에 생성한다.
/// 속성 시너지(DashTrailEffect)로 활성화된다.
/// </summary>
public class DashTrailSpawner : IDisposable
{
    private readonly DashAbility _dash;
    private readonly ActorBase _owner;
    private readonly IBattleEnvironment _env;

    private int _projectileId;

    public DashTrailSpawner(DashAbility dash, ActorBase owner, IBattleEnvironment env)
    {
        _dash = dash;
        _owner = owner;
        _env = env;

        _dash.onDashStarted += OnDashStarted;
    }

    public void Dispose()
    {
        _dash.onDashStarted -= OnDashStarted;
    }

    public void Enable(int projectileId)
    {
        var role = _env.GetProjectile(projectileId);
        if (role == null)
        {
            return;
        }

        _env.spawner.InitPool(role);   // 풀이 없으면 Spawn이 실패하므로 먼저 준비
        _projectileId = projectileId;
    }

    private void OnDashStarted(Vector3 startPos)
    {
        if (_projectileId == 0)
        {
            return;
        }

        var role = _env.GetProjectile(_projectileId);
        var zone = _env.spawner.Spawn<ActorProjectile, ProjectileDefinition>(role, startPos);
        zone?.Shot(_owner);
    }
}
