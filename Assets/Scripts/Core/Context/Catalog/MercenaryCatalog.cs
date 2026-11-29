using System;
using System.Collections.Generic;
using UnityEngine;


public class MercenaryCatalog
{
    private readonly RoleFactory _factory;

    private Dictionary<int, MercenaryDefinition> _definitions = new();

    /// <summary>
    /// key : mercenary Id
    /// value : mercenary data
    /// </summary>
    private readonly Dictionary<int, Mercenary> _dic = new();
    private readonly List<Mercenary> _list = new();
    public IReadOnlyList<Mercenary> list => _list;

    public MercenaryCatalog(RoleFactory factory)
    {
        _factory = factory;
    }

    public void Setup(Dictionary<int, MercenaryDefinition> mercenaryDefinitions)
    {
        if (_factory == null)
        {
            throw new InvalidOperationException("RoleFactory is required before Setup");
        }

        _definitions = new Dictionary<int, MercenaryDefinition>(mercenaryDefinitions);

        _dic.Clear();
        _list.Clear();

        foreach (var pair in mercenaryDefinitions)
        {
            if (_dic.TryAdd(pair.Key, (Mercenary)_factory.Create(pair.Value)) == false)
            {
                throw new InvalidOperationException($"Duplicate Mercenary ID detected: {pair.Key}");
            }
        }
        _list.AddRange(_dic.Values);
    }

    public void InitializeServer(List<MercenaryPVO> pvos)
    {
        foreach (var pvo in pvos)
        {
            ApplyPVO(pvo);
        }
    }

    public void ApplyPVOs(Dictionary<int, MercenaryPVO> pvos)
    {
        foreach (var mercenary in _dic.Values)
        {
            if (pvos.TryGetValue(mercenary.Id, out var pvo))
            {
                ApplyPVO(pvo);
            }
        }
    }

    public void ApplyPVO(MercenaryPVO pvo)
    {
        if (_dic.TryGetValue(pvo.id, out var mercenary))
        {
            mercenary.ApplyPVO(pvo);
        }
        else
        {
            Debug.LogWarning($"Mercenary with ID {pvo.id} not found in the dictionary.");
        }
    }

    public MercenaryDefinition GetDefinitionById(int id)
    {
        _definitions.TryGetValue(id, out var definition);
        return definition;
    }

    public Mercenary GetByIndex(int index)
    {
        if (index < 0 || index >= _list.Count)
        {
            return null;
        }

        return _list[index];
    }

    public Mercenary GetById(int id)
    {
        _dic.TryGetValue(id, out var mercenary);
        return mercenary;
    }

    public Mercenary GetNext(Mercenary mercenary)
    {
        return GetOffset(mercenary, 1);
    }

    public Mercenary GetPrev(Mercenary mercenary)
    {
        return GetOffset(mercenary, -1);
    }

    public bool IsOwned(int id)
    {
        return _dic.TryGetValue(id, out var mercenary) && mercenary.isOwned;
    }

    public int CalcIndex(int index)
    {
        if (index < 0)
        {
            index = _list.Count - 1;
        }
        if (index >= _list.Count)
        {
            index = 0;
        }

        return index;
    }

    private Mercenary GetOffset(Mercenary mercenary, int offset)
    {
        if (mercenary == null)
        {
            return null;
        }

        int index = _list.IndexOf(mercenary);
        if (index < 0)
        {
            return null;
        }

        return _list[CalcIndex(index + offset)];
    }
}