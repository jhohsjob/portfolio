using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary> 다음에 사용할 스킬을 고르는 정책. 용병은 레벨, 몬스터는 가중치/체력 구간 </summary>
public interface ISkillPolicy
{
    void Setup(IReadOnlyList<Skill> skills);
    Skill PickNext(IReadOnlyList<Skill> skills);   // 사용할 스킬이 없으면 null
}

/// <summary> 액터가 가진 스킬들을 틱하고, 한 번에 하나만 사용하도록 관리한다 </summary>
public class SkillController
{
    private readonly List<Skill> _skills = new();
    private readonly ISkillPolicy _policy;
    private readonly Func<bool> _canAct;

    /// <summary> 스킬 사용 중이라 이동을 멈춰야 하는지 </summary>
    public bool blocksMove
    {
        get
        {
            foreach (var skill in _skills)
            {
                if (skill.blocksMove == true)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public SkillController(ISkillPolicy policy, Func<bool> canAct = null)
    {
        _policy = policy;
        _canAct = canAct;
    }

    public void Init(IEnumerable<Skill> skills, Transform target = null)
    {
        _skills.Clear();
        _skills.AddRange(skills);

        Restart(target);
    }

    /// <summary> 풀에서 재사용할 때처럼 처음 상태로 다시 시작한다 </summary>
    public void Restart(Transform target = null)
    {
        foreach (var skill in _skills)
        {
            skill.SetTarget(target);
        }

        _policy.Setup(_skills);
    }

    public void Update(float deltaTime)
    {
        if (_canAct != null && _canAct() == false)
        {
            return;
        }

        bool busy = false;
        foreach (var skill in _skills)
        {
            skill.Tick(deltaTime);
            busy |= skill.isBusy;
        }

        if (busy == true)
        {
            return;
        }

        _policy.PickNext(_skills)?.TryBegin();
    }

    /// <summary> 용병 전용: 스킬 단계를 올린다 </summary>
    public void Upgrade(int steps)
    {
        if (_policy is LevelSkillPolicy level)
        {
            level.Upgrade(_skills, steps);
        }
    }

    public void Clear()
    {
        foreach (var skill in _skills)
        {
            skill.Clear();
        }
    }
}
