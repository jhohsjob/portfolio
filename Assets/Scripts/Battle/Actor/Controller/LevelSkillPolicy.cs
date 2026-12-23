using System;
using System.Collections.Generic;


/// <summary> 레벨에 해당하는 스킬 하나만 활성화해 자동 사용한다 (기존 SkillSelector의 동작) </summary>
public class LevelSkillPolicy : ISkillPolicy
{
    private int _level = 1;
    private Skill _current;

    public void Setup(IReadOnlyList<Skill> skills)
    {
        _level = 1;
        _current = null;

        Use(skills);
    }

    public Skill PickNext(IReadOnlyList<Skill> skills)
    {
        return _current != null && _current.CanUse() ? _current : null;
    }

    public void Upgrade(IReadOnlyList<Skill> skills, int steps)
    {
        SetLevel(skills, Math.Min(_level + steps, skills.Count));
    }

    private void SetLevel(IReadOnlyList<Skill> skills, int level)
    {
        if (level < 1 || level > skills.Count)
        {
            return;
        }

        if (_level == level)
        {
            return;
        }

        _level = level;

        Use(skills);
    }

    private void Use(IReadOnlyList<Skill> skills)
    {
        if (skills.Count == 0 || _level < 1 || _level > skills.Count)
        {
            return;
        }

        _current?.SetActive(false);

        _current = skills[_level - 1];
        _current.SetActive(true);
    }
}
