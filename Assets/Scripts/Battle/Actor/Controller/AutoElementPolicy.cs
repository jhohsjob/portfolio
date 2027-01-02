using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 자동전투의 속성 사용 판단. 강화를 우선하고, 스킬은 위급하거나 더 강화할 수 없을 때 쓴다.
/// </summary>
public class AutoElementPolicy
{
    private const float Interval = 0.5f;
    private const float SkillInterval = 3f;     // 스톡을 연달아 쓰지 않는다
    private const float LowHpRatio = 0.4f;
    private const float SurroundRadius = 2.5f;
    private const int SurroundCount = 5;

    private static readonly ElementType[] _types =
    {
        ElementType.Water,
        ElementType.Nature,
        ElementType.Fire,
    };

    private readonly IBattleEnvironment _env;
    private readonly PlayerElementController _elements;
    private readonly List<Enemy> _enemies = new();

    private float _nextTime;
    private float _nextSkillTime;

    public AutoElementPolicy(IBattleEnvironment env, PlayerElementController elements)
    {
        _env = env;
        _elements = elements;
    }

    public void Tick(Vector3 position, float hpRatio, ElementSkillSet skillSet)
    {
        if (Time.time < _nextTime)
        {
            return;
        }
        _nextTime = Time.time + Interval;

        if (Time.time >= _nextSkillTime && ShouldUseSkill(position, hpRatio))
        {
            _nextSkillTime = Time.time + SkillInterval;
            _elements.CastSkill(skillSet);
            return;
        }

        TryLevelUp();
    }

    private bool ShouldUseSkill(Vector3 position, float hpRatio)
    {
        var request = _elements.collector.PeekSkill();
        if (request.isValid == false)
        {
            return false;
        }

        if (hpRatio <= LowHpRatio)
        {
            return true;
        }

        _env.GetEnemiesInRadius(position, SurroundRadius, _enemies);
        if (_enemies.Count >= SurroundCount)
        {
            return true;
        }

        // 소모할 속성이 모두 최대 레벨이면 아낄 이유가 없다
        foreach (var type in _types)
        {
            if ((request.mask & ElementMask.Of(type)) != 0 && _elements.collector.GetProgress(type).isMax == false)
            {
                return false;
            }
        }

        return true;
    }

    // 레벨이 낮은 속성부터 올려 시너지(두 속성 2레벨)를 빨리 연다
    private void TryLevelUp()
    {
        ElementType best = ElementType.None;
        ElementProgress bestProgress = default;

        foreach (var type in _types)
        {
            var progress = _elements.collector.GetProgress(type);
            if (progress.canLevelUp == false)
            {
                continue;
            }

            if (best == ElementType.None
                || progress.level < bestProgress.level
                || (progress.level == bestProgress.level && progress.count > bestProgress.count))
            {
                best = type;
                bestProgress = progress;
            }
        }

        if (best != ElementType.None)
        {
            _elements.TryLevelUp(best);
        }
    }
}
