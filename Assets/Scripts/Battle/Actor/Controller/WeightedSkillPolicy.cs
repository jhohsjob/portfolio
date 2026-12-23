using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 모든 스킬을 활성화하고, 사용 가능한 후보(쿨타임/사거리/체력 구간) 중 가중치로 하나를 고른다.
/// slots는 skills와 같은 순서여야 한다.
/// </summary>
public class WeightedSkillPolicy : ISkillPolicy
{
    private readonly IReadOnlyList<MonsterSkillSlot> _slots;
    private readonly Func<float> _getHpRatio;
    private const float HpEpsilon = 0.0001f;

    private readonly List<int> _candidates = new();

    public WeightedSkillPolicy(IReadOnlyList<MonsterSkillSlot> slots, Func<float> getHpRatio)
    {
        _slots = slots;
        _getHpRatio = getHpRatio;
    }

    public void Setup(IReadOnlyList<Skill> skills)
    {
        foreach (var skill in skills)
        {
            skill.SetActive(true);
        }
    }

    public Skill PickNext(IReadOnlyList<Skill> skills)
    {
        float hpRatio = _getHpRatio != null ? _getHpRatio() : 1f;
        float totalWeight = 0f;

        _candidates.Clear();

        for (int i = 0; i < skills.Count && i < _slots.Count; i++)
        {
            var slot = _slots[i];

            // 인스펙터에서 새로 추가한 슬롯은 필드 초기값이 적용되지 않고 0이 될 수 있으므로 0을 기본값으로 해석한다
            float weight = GetWeight(slot);
            float maxHpRatio = GetMaxHpRatio(slot);

            if (hpRatio < slot.minHpRatio - HpEpsilon || hpRatio > maxHpRatio + HpEpsilon)
            {
                continue;
            }

            if (skills[i].CanUse() == false)
            {
                continue;
            }

            _candidates.Add(i);
            totalWeight += weight;
        }

        if (_candidates.Count == 0)
        {
            return null;
        }

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        foreach (int index in _candidates)
        {
            roll -= GetWeight(_slots[index]);
            if (roll < 0f)
            {
                return skills[index];
            }
        }

        return skills[_candidates[_candidates.Count - 1]];
    }

    // weight 0은 기본값 1로 취급한다 (슬롯을 쓰지 않으려면 목록에서 뺀다)
    private static float GetWeight(MonsterSkillSlot slot)
    {
        return slot.weight > 0f ? slot.weight : 1f;
    }

    // maxHpRatio 0은 상한 없음(100%)으로 취급한다
    private static float GetMaxHpRatio(MonsterSkillSlot slot)
    {
        return slot.maxHpRatio > 0f ? slot.maxHpRatio : 1f;
    }
}
