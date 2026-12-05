using System;
using System.Collections.Generic;


public class ElementSynergySystem
{
    private readonly List<ElementSynergyDefinition> _defs = new();
    private readonly HashSet<int> _active = new();

    public void Init(IReadOnlyList<ElementSynergyDefinition> defs)
    {
        _defs.Clear();
        _active.Clear();

        if (defs != null)
        {
            _defs.AddRange(defs);
        }
    }

    /// <summary> 이번 호출에서 새로 충족된 시너지를 result에 담는다. (레벨은 내려가지 않으므로 한 번 발동하면 유지) </summary>
    public void Evaluate(Func<ElementType, int> getLevel, List<ElementSynergyDefinition> result)
    {
        result.Clear();

        foreach (var def in _defs)
        {
            if (_active.Contains(def.Id))
            {
                continue;
            }

            if (def.IsSatisfied(getLevel))
            {
                _active.Add(def.Id);
                result.Add(def);
            }
        }
    }
}