using System;
using UnityEngine;


[Serializable]
public class ElementRequirement
{
    public ElementType type;
    [Min(1)]
    public int minLevel = 1;
}

[CreateAssetMenu(menuName = "GameDefinition/ElementSynergyDefinition")]
public class ElementSynergyDefinition : DefinitionBase
{
    public ElementRequirement[] requirements;
    public ElementEffectDefinition[] effects;

    public bool IsSatisfied(Func<ElementType, int> getLevel)
    {
        if (requirements == null || requirements.Length == 0)
        {
            return false;
        }

        foreach (var req in requirements)
        {
            if (getLevel(req.type) < req.minLevel)
            {
                return false;
            }
        }
        return true;
    }

    public string GetNameKey() => $"synergy_name_{Id}";
}