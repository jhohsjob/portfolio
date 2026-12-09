using System;
using System.Collections.Generic;


public static class ElementMask
{
    public static int Of(ElementType type) => type == ElementType.None ? 0 : 1 << (int)type;
}

public readonly struct ElementProgress
{
    public readonly int level;
    public readonly int count;      // 보유 스톡
    public readonly int required;   // 다음 레벨 비용, 0이면 최대 레벨

    public bool isMax => required <= 0;
    public bool canLevelUp => required > 0 && count >= required;

    public ElementProgress(int level, int count, int required)
    {
        this.level = level;
        this.count = count;
        this.required = required;
    }
}

public readonly struct ElementSkillRequest
{
    public readonly int mask;     // 최대 스톡을 가진 속성들의 비트마스크
    public readonly int tier;     // 1부터 시작하는 단계
    public readonly int amount;   // 각 속성에서 소모할 양

    public bool isValid => mask != 0 && tier > 0;

    public ElementSkillRequest(int mask, int tier, int amount)
    {
        this.mask = mask;
        this.tier = tier;
        this.amount = amount;
    }
}

public class ElementCollector
{
    private static readonly ElementType[] _types =
    {
        ElementType.Water,
        ElementType.Nature,
        ElementType.Fire,
    };

    private readonly Dictionary<ElementType, ElementDefinition> _defs = new();
    private readonly Dictionary<ElementType, int> _stocks = new();
    private readonly Dictionary<ElementType, int> _levels = new();
    private readonly Dictionary<ElementType, ElementProgress> _progress = new();

    /// <summary> (속성, 새 레벨) </summary>
    public Action<ElementType, int> onLevelup;

    public void Init(ElementCatalog catalog)
    {
        _defs.Clear();
        _stocks.Clear();
        _levels.Clear();
        _progress.Clear();

        foreach (var def in catalog.list)
        {
            _defs[def.elementType] = def;
            _stocks[def.elementType] = 0;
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
        if (_defs.ContainsKey(type) == false)
        {
            return;
        }

        _stocks[type]++;
        RefreshProgress(type);
        NotifyChanged();
    }

    /// <summary> 스톡을 소모해 레벨업. 비용이 부족하거나 최대 레벨이면 false </summary>
    public bool TryLevelUp(ElementType type)
    {
        if (_defs.TryGetValue(type, out var def) == false)
        {
            return false;
        }

        int level = _levels[type];
        int cost = def.GetRequiredCount(level);
        if (cost <= 0 || _stocks[type] < cost)
        {
            return false;
        }

        _stocks[type] -= cost;
        _levels[type] = level + 1;
        RefreshProgress(type);

        onLevelup?.Invoke(type, level + 1);
        NotifyChanged();

        return true;
    }

    /// <summary> 스톡이 가장 많은 속성(동률이면 모두)과 소모량. 소모는 하지 않는다 </summary>
    public ElementSkillRequest PeekSkill()
    {
        int max = 0;
        foreach (var type in _types)
        {
            if (_stocks.TryGetValue(type, out var stock) && stock > max)
            {
                max = stock;
            }
        }

        // 가장 높은 단계부터 확인
        var costs = GameConfig.ElementSkillCosts;
        int tier = 0;
        for (int i = costs.Length - 1; i >= 0; i--)
        {
            if (max >= costs[i])
            {
                tier = i + 1;
                break;
            }
        }

        if (tier == 0)
        {
            return default;
        }

        int mask = 0;
        foreach (var type in _types)
        {
            if (_stocks.TryGetValue(type, out var stock) && stock == max)
            {
                mask |= ElementMask.Of(type);
            }
        }

        return new ElementSkillRequest(mask, tier, costs[tier - 1]);
    }

    public void ConsumeSkill(ElementSkillRequest request)
    {
        if (request.isValid == false)
        {
            return;
        }

        foreach (var type in _types)
        {
            if ((request.mask & ElementMask.Of(type)) == 0 || _stocks.ContainsKey(type) == false)
            {
                continue;
            }

            _stocks[type] = Math.Max(0, _stocks[type] - request.amount);
            RefreshProgress(type);
        }

        NotifyChanged();
    }

    private void RefreshProgress(ElementType type)
    {
        int level = _levels[type];
        _progress[type] = new ElementProgress(level, _stocks[type], _defs[type].GetRequiredCount(level));
    }

    private void NotifyChanged()
    {
        EventHelper.Send(EventName.AddElement, this, _progress);
        EventHelper.Send(EventName.ElementSkillPreview, this, PeekSkill());
    }
}