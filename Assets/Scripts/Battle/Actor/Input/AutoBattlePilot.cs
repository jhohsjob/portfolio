using System;
using UnityEngine;


/// <summary>
/// 자동전투의 이동/대시 판단. 화면 안의 적을 쫓아가 일정 거리에서 멈추고, 더 가까운 드롭이 있으면 먼저 줍는다.
/// </summary>
public class AutoBattlePilot
{
    private const float SearchRadius = 20f;       // 화면 안 판정은 GetNearestEnemy가 한다
    private const float StopDistance = 1.2f;      // 이 거리까지 다가가면 멈춘다
    private const float BossStopDistance = 1.8f;
    private const float ResumeMargin = 0.4f;      // 멈춘 뒤 이만큼 멀어져야 다시 쫓는다
    private const float SwitchMargin = 0.5f;      // 이만큼 더 가까워야 목표를 바꾼다
    private const float DashDistance = float.PositiveInfinity; // 접근 대시 끔. 3f면 3보다 먼 목표에 대시한다
    private const float DropRadius = 5f;

    private readonly IBattleEnvironment _env;

    private Func<Bounds> _getMapBounds;
    private Enemy _target;
    private bool _holding;

    public bool wantsDash { get; private set; }

    public AutoBattlePilot(IBattleEnvironment env)
    {
        _env = env;
    }

    public void SetBounds(Func<Bounds> getMapBounds)
    {
        _getMapBounds = getMapBounds;
    }

    public void Reset()
    {
        _target = null;
        _holding = false;
        wantsDash = false;
    }

    public Vector2 Evaluate(Vector2 position, Vector2 extents)
    {
        wantsDash = false;

        UpdateTarget(position);

        float enemyDistance = _target != null ? Vector2.Distance(position, _target.transform.position) : float.MaxValue;

        var drop = _env.GetNearestDrop(position, DropRadius);
        if (drop != null && Vector2.Distance(position, drop.position) < enemyDistance)
        {
            _holding = false;
            return DirectionTo(position, drop.position, extents);
        }

        if (_target == null)
        {
            return Vector2.zero;
        }

        float stop = _target.grade == MonsterGrade.Boss ? BossStopDistance : StopDistance;
        _holding = enemyDistance <= (_holding ? stop + ResumeMargin : stop);
        if (_holding)
        {
            return Vector2.zero;
        }

        var direction = DirectionTo(position, _target.transform.position, extents);
        wantsDash = direction != Vector2.zero && enemyDistance > DashDistance;

        return direction;
    }

    private void UpdateTarget(Vector2 position)
    {
        // 죽은 적은 상태가 None이 된다
        if (_target != null && _target.state.current is ActorState.None or ActorState.Die)
        {
            _target = null;
            _holding = false;
        }

        var nearest = _env.GetNearestEnemy(position, Vector3.right, SearchRadius, 360f);
        if (nearest == null)
        {
            _target = null;
            _holding = false;
            return;
        }

        if (_target == null
            || Vector2.Distance(position, nearest.position) + SwitchMargin < Vector2.Distance(position, _target.transform.position))
        {
            _target = nearest.GetComponent<Enemy>();
            _holding = false;
        }
    }

    // 맵 밖의 목표는 벽을 밀지 않도록 갈 수 있는 위치로 당긴다
    private Vector2 DirectionTo(Vector2 position, Vector2 goal, Vector2 extents)
    {
        Bounds bounds = _getMapBounds?.Invoke() ?? new Bounds();
        if (bounds.size != Vector3.zero)
        {
            goal.x = Mathf.Clamp(goal.x, bounds.min.x + extents.x, bounds.max.x - extents.x);
            goal.y = Mathf.Clamp(goal.y, bounds.min.y + extents.y, bounds.max.y - extents.y);
        }

        Vector2 delta = goal - position;
        return delta.sqrMagnitude > 0.01f ? delta.normalized : Vector2.zero;
    }
}