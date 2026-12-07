using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementSkillDefinition")]
public class ElementSkillDefinition : DefinitionBase
{
    public ElementType[] elements;            // 1개=단일, 2개=조합, 3개=궁극
    public ElementEffectDefinition[] effects; // 즉시 효과 (회복, 대시 재충전 등)

    [Header("Burst (1회 범위 공격, 피해 0이면 없음)")]
    public float damageMultiplier = 0f;       // 공격력 배율 (DamageCalculator의 multiplier)
    public float radius = 3f;
    public float radiusPerStock = 0.2f;       // 소모 스톡 1개당 반경 증가
    public float powerPerStock = 0.2f;        // 소모 스톡 1개당 피해 증가율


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

    public bool hasBurst => damageMultiplier > 0f;

    public float GetRadius(int amount) => radius + Mathf.Max(0, amount - 1) * radiusPerStock;
    public float GetDamageScale(int amount) => 1f + Mathf.Max(0, amount - 1) * powerPerStock;

    public string GetNameKey() => $"element_skill_name_{Id}";
}