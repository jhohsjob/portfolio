using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementSkillSet")]
public class ElementSkillSet : ScriptableObject
{
    [Tooltip("이 세트에 없는 mask를 조회할 때 사용할 상위 세트")]
    public ElementSkillSet baseSet;

    public ElementSkillDefinition[] skills;

    [NonSerialized]
    private Dictionary<int, ElementSkillDefinition> _byMask;

    public ElementSkillDefinition GetSkill(int mask)
    {
        return GetSkill(mask, 0);
    }

    // 순환 참조로 무한 재귀가 나지 않도록 깊이를 제한한다
    private ElementSkillDefinition GetSkill(int mask, int depth)
    {
        if (depth > MaxDepth)
        {
            Debug.LogError($"[{name}] baseSet 체인이 너무 깁니다. 순환 참조를 확인하세요.", this);
            return null;
        }

        if (_byMask == null)
        {
            Build();
        }

        if (_byMask.TryGetValue(mask, out var skill))
        {
            return skill;
        }

        return baseSet != null ? baseSet.GetSkill(mask, depth + 1) : null;
    }

    private const int MaxDepth = 8;

    private void Build()
    {
        _byMask = new Dictionary<int, ElementSkillDefinition>();

        if (skills == null)
        {
            return;
        }

        foreach (var skill in skills)
        {
            if (skill == null)
            {
                continue;
            }

            if (_byMask.TryAdd(skill.mask, skill) == false)
            {
                Debug.LogError($"[{name}] 중복 mask: {skill.name}", this);
            }
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        _byMask = null;     // 인스펙터 수정 시 캐시 무효화

        if (baseSet == this)
        {
            Debug.LogWarning($"[{name}] baseSet이 자기 자신입니다.", this);
            baseSet = null;
        }
        else if (HasCycle())
        {
            Debug.LogWarning($"[{name}] baseSet 순환 참조가 있습니다.", this);
        }

        if (skills == null)
        {
            return;
        }

        var seen = new HashSet<int>();
        foreach (var skill in skills)
        {
            if (skill == null)
            {
                Debug.LogWarning($"[{name}] 비어 있는 슬롯이 있습니다.", this);
                continue;
            }

            if (seen.Add(skill.mask) == false)
            {
                Debug.LogWarning($"[{name}] mask 중복: {skill.name}", this);
            }
        }
    }

    private bool HasCycle()
    {
        var visited = new HashSet<ElementSkillSet> { this };
        var current = baseSet;

        while (current != null)
        {
            if (visited.Add(current) == false)
            {
                return true;
            }
            current = current.baseSet;
        }

        return false;
    }
#endif
}