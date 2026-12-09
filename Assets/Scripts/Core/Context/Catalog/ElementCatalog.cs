using System;
using System.Collections.Generic;


public class ElementCatalog
{
    private readonly Dictionary<ElementType, ElementDefinition> _dic = new();
    private readonly List<ElementDefinition> _list = new();
    public IReadOnlyList<ElementDefinition> list => _list;

    private readonly List<ElementSynergyDefinition> _synergies = new();
    public IReadOnlyList<ElementSynergyDefinition> synergies => _synergies;

    public void Setup(Dictionary<int, ElementDefinition> definitions)
    {
        _dic.Clear();
        _list.Clear();

        foreach (var definition in definitions.Values)
        {
            if (_dic.TryAdd(definition.elementType, definition) == false)
            {
                throw new InvalidOperationException($"Duplicate Element type detected: {definition.elementType}");
            }
        }
        _list.AddRange(_dic.Values);
    }
    public ElementDefinition GetByType(ElementType type)
    {
        _dic.TryGetValue(type, out var definition);
        return definition;
    }

    #region synergy

    public void SetupSynergies(Dictionary<int, ElementSynergyDefinition> definitions)
    {
        _synergies.Clear();
        _synergies.AddRange(definitions.Values);
    }

    #endregion
}