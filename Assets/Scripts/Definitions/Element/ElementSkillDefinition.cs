using System;
using UnityEngine;


[Serializable]
public class ElementSkillTier
{
    public float damageMultiplier = 0f;   // 0이면 이 단계는 범위 공격 없음
    public float radius = 3f;
    public ElementEffectDefinition[] effects;   // 이 단계에서만 적용되는 효과
}

[CreateAssetMenu(menuName = "GameDefinition/ElementSkillDefinition")]
public class ElementSkillDefinition : DefinitionBase
{
    public ElementType[] elements;            // 1개=단일, 2개=조합, 3개=궁극

    [Tooltip("모든 단계에서 공통으로 적용되는 효과 (예: 대시 재충전)")]
    public ElementEffectDefinition[] commonEffects;

    [Header("단계별 범위 공격 (인덱스 0 = 1단계)")]
    public ElementSkillTier[] tiers = new ElementSkillTier[3];

    public int mask
    {
        get
        {
            int m = 0;
            if (elements != null)
            {
                foreach (var e in elements)
                {
                    m |= ElementMask.Of(e);
                }
            }
            return m;
        }
    }

    /// <summary> tier(1~)에 해당하는 설정. 배열이 짧으면 마지막 단계를 사용 </summary>
    public ElementSkillTier GetTier(int tier)
    {
        if (tiers == null || tiers.Length == 0)
        {
            return null;
        }

        int index = Mathf.Clamp(tier - 1, 0, tiers.Length - 1);
        return tiers[index];
    }

    public string GetNameKey() => $"element_skill_name_{Id}";
}