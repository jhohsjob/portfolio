using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 액터의 겹침을 위치 보정으로 해소한다. 적끼리 분리한 뒤 용병과의 겹침을 해소한다.
/// 적 목록은 소유하지 않으며, 호출 시점은 ActorWorld가 정한다.
/// </summary>
public class EnemySeparation
{
    // 적끼리 밀어내는 거리와 속도 (적 스프라이트 크기에 맞춰 조정)
    private const float SeparationRadius = 0.5f;
    private const float SeparationSpeed = 2f;

    // 플레이어와 접촉 중인 적은 덜 밀어서 피해 판정(접촉)이 끊기지 않게 한다
    private const float ContactKeepDistance = 0.8f;
    private const float ContactPushScale = 0.35f;

    // 콜라이더 반지름 합(약 0.5)보다 작아야 접촉 피해가 유지된다
    private const float PlayerKeepDistance = 0.4f;

    // 공간 해시 그리드 (셀 크기 = SeparationRadius). 매 프레임 재사용하므로 GC가 발생하지 않는다.
    private readonly Dictionary<long, int> _grid = new();
    private Vector2[] _pos = new Vector2[128];
    private Vector2[] _push = new Vector2[128];
    private int[] _next = new int[128];
    private int[] _cx = new int[128];
    private int[] _cy = new int[128];
    private bool[] _active = new bool[128];

    public void Tick(IReadOnlyList<Enemy> enemies, Transform target, Bounds mapBounds, float dt)
    {
        if (dt <= 0f)                       // 일시정지(timeScale 0)에서는 건너뜀
        {
            return;
        }

        ApplySeparation(enemies, target, dt);
        ResolvePlayerOverlap(enemies, target, mapBounds); // 분리 결과에 덮이지 않도록 마지막에 적용
    }

    private static long CellKey(int cx, int cy)
    {
        return ((long)cx << 32) ^ (uint)cy;
    }

    private void EnsureCapacity(int count)
    {
        if (_pos.Length >= count)
        {
            return;
        }

        int size = Mathf.NextPowerOfTwo(count);
        _pos = new Vector2[size];
        _push = new Vector2[size];
        _next = new int[size];
        _cx = new int[size];
        _cy = new int[size];
        _active = new bool[size];
    }

    /// <summary> 일반 몬스터는 용병에게 밀리고, 보스는 용병을 밀어낸다. 대시 중에는 통과한다 </summary>
    private void ResolvePlayerOverlap(IReadOnlyList<Enemy> enemies, Transform target, Bounds mapBounds)
    {
        if (target == null
            || target.TryGetComponent(out Player player) == false
            || player.state.current is ActorState.None or ActorState.Die or ActorState.Dash)
        {
            return;
        }

        Vector2 center = target.position;

        foreach (var enemy in enemies)
        {
            if (enemy == null || enemy.state.HasState(ActorState.Die))
            {
                continue;
            }

            if (enemy.grade == MonsterGrade.Boss)
            {
                PushPlayer(player, enemy, mapBounds);
                center = target.position;   // 이후 일반 몬스터는 옮겨진 위치를 기준으로 처리
                continue;
            }

            Vector2 delta = (Vector2)enemy.transform.position - center;
            if (delta.sqrMagnitude >= PlayerKeepDistance * PlayerKeepDistance)
            {
                continue;
            }

            Vector2 dir = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector2.right;
            Vector3 position = center + dir * PlayerKeepDistance;
            position.z = enemy.transform.position.z;
            enemy.transform.position = position;
        }
    }

    private void PushPlayer(Player player, Enemy boss, Bounds mapBounds)
    {
        Transform target = player.transform;
        Vector3 bossPos = boss.transform.position;

        // 예고 중 커진 크기(windupScale)를 반영
        float keep = PlayerKeepDistance * boss.transform.localScale.x;

        Vector2 delta = target.position - bossPos;
        if (delta.sqrMagnitude >= keep * keep)
        {
            return;
        }

        Vector2 dir = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector2.right;
        Vector3 position = (Vector2)bossPos + dir * keep;

        Vector2 extents = player.extents;
        position.x = Mathf.Clamp(position.x, mapBounds.min.x + extents.x, mapBounds.max.x - extents.x);
        position.y = Mathf.Clamp(position.y, mapBounds.min.y + extents.y, mapBounds.max.y - extents.y);
        position.z = target.position.z;

        target.position = position;
    }

    private void ApplySeparation(IReadOnlyList<Enemy> enemies, Transform target, float dt)
    {
        int count = enemies.Count;
        if (count < 2)
        {
            return;
        }

#if DEBUG_MODE
        if (DebugBattleInput.debugEnemyPause == true)
        {
            return;
        }
#endif

        EnsureCapacity(count);

        // 1) 위치 수집 + 그리드 등록
        _grid.Clear();
        float inv = 1f / SeparationRadius;

        for (int i = 0; i < count; i++)
        {
            var enemy = enemies[i];
            if (enemy == null || enemy.state.HasState(ActorState.Die))
            {
                _active[i] = false;
                continue;
            }

            _active[i] = true;
            _push[i] = Vector2.zero;

            Vector2 p = enemy.transform.position;
            _pos[i] = p;

            int cx = Mathf.FloorToInt(p.x * inv);
            int cy = Mathf.FloorToInt(p.y * inv);
            _cx[i] = cx;
            _cy[i] = cy;

            long key = CellKey(cx, cy);
            _next[i] = _grid.TryGetValue(key, out int head) ? head : -1;
            _grid[key] = i;
        }

        // 2) 이웃 셀(3x3)만 검사해서 겹친 쌍을 밀어냄
        float radiusSqr = SeparationRadius * SeparationRadius;

        for (int i = 0; i < count; i++)
        {
            if (_active[i] == false)
            {
                continue;
            }

            Vector2 pa = _pos[i];

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (_grid.TryGetValue(CellKey(_cx[i] + dx, _cy[i] + dy), out int j) == false)
                    {
                        continue;
                    }

                    for (; j >= 0; j = _next[j])
                    {
                        if (j <= i)     // 각 쌍은 한 번만 처리
                        {
                            continue;
                        }

                        Vector2 delta = pa - _pos[j];
                        float sqr = delta.sqrMagnitude;
                        if (sqr >= radiusSqr)
                        {
                            continue;
                        }

                        float dist = Mathf.Sqrt(sqr);
                        Vector2 dir;
                        if (dist < 0.0001f)
                        {
                            // 완전히 같은 위치면 인덱스 기반으로 방향을 정해 서로 다른 쪽으로 밀어냄
                            float angle = (i * 37 + j * 17) * Mathf.Deg2Rad;
                            dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                            dist = 0f;
                        }
                        else
                        {
                            dir = delta / dist;
                        }

                        // 겹친 정도(0~1)만큼 밀어냄
                        Vector2 push = dir * ((SeparationRadius - dist) / SeparationRadius);
                        _push[i] += push;
                        _push[j] -= push;
                    }
                }
            }
        }

        // 3) 적용 (플레이어 접촉 중인 적은 약하게)
        bool hasTarget = target != null;
        Vector2 targetPos = hasTarget ? (Vector2)target.position : Vector2.zero;
        float keepSqr = ContactKeepDistance * ContactKeepDistance;

        for (int i = 0; i < count; i++)
        {
            if (_active[i] == false || _push[i] == Vector2.zero)
            {
                continue;
            }

            float scale = 1f;
            if (hasTarget && (_pos[i] - targetPos).sqrMagnitude < keepSqr)
            {
                scale = ContactPushScale;
            }

            Vector2 move = Vector2.ClampMagnitude(_push[i], 1f) * (SeparationSpeed * dt * scale);
            enemies[i].transform.position += (Vector3)move;
        }
    }
}
