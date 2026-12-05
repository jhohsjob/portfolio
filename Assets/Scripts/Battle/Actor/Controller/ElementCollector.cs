using System;
using System.Collections.Generic;


public readonly struct ElementProgress
{
    public readonly int level;
    public readonly int count;
    public readonly int required;   // 0이면 최대 레벨

    public bool isMax => required <= 0;

    public ElementProgress(int level, int count, int required)
    {
        this.level = level;
        this.count = count;
        this.required = required;
    }
}

public class ElementCollector
{
    private readonly Dictionary<ElementType, ElementDefinition> _defs = new();
    private readonly Dictionary<ElementType, int> _counts = new();
    private readonly Dictionary<ElementType, int> _levels = new();
    private readonly Dictionary<ElementType, ElementProgress> _progress = new();

    /// <summary> (속성, 새 레벨) </summary>
    public Action<ElementType, int> onLevelup;

    public void Init(ElementCatalog catalog)
    {
        _defs.Clear();
        _counts.Clear();
        _levels.Clear();
        _progress.Clear();

        foreach (var def in catalog.list)
        {
            _defs[def.elementType] = def;
            _counts[def.elementType] = 0;
            _levels[def.elementType] = 0;
            RefreshProgress(def.elementType);
        }

        NotifyChanged();
    }

    public int GetLevel(ElementType type)
    {
        return _levels.TryGetValue(type, out var level) ? level : 0;
    }

    public ElementProgress GetProgress(ElementType type)
    {
        return _progress.TryGetValue(type, out var p) ? p : default;
    }

    public void AddElement(ActorDIElement element)
    {
        if (element == null)
        {
            return;
        }

        AddElement(element.elementType);
    }

    public void AddElement(ElementType type)
    {
        if (_defs.TryGetValue(type, out var def) == false)
        {
            return;
        }

        int level = _levels[type];

        if (level >= def.maxLevel)
        {
            return;
        }

        int count = _counts[type] + 1;
        int newLevel = level;

        if (count >= def.GetRequiredCount(level))
        {
            count = 0;
            newLevel = level + 1;
            _levels[type] = newLevel;
        }

        _counts[type] = count;
        RefreshProgress(type);

        if (newLevel != level)
        {
            onLevelup?.Invoke(type, newLevel);
        }

        NotifyChanged();
    }

    private void RefreshProgress(ElementType type)
    {
        int level = _levels[type];
        _progress[type] = new ElementProgress(level, _counts[type], _defs[type].GetRequiredCount(level));
    }

    private void NotifyChanged()
    {
        EventHelper.Send(EventName.AddElement, this, _progress);
    }
}