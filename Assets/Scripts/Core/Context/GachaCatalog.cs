using System;
using System.Collections.Generic;
using UnityEngine;


public class GachaCatalog
{
    /// <summary>
    /// key : gacha Id
    /// value : gacha data
    /// </summary>
    private readonly Dictionary<int, Gacha> _dic = new();
    private readonly List<Gacha> _list = new();
    public IReadOnlyList<Gacha> list => _list;

    public void Setup(Dictionary<int, GachaDefinition> gachaDefinitions)
    {
        _dic.Clear();
        _list.Clear();

        foreach (var pair in gachaDefinitions)
        {
            if (_dic.TryAdd(pair.Key, new Gacha(pair.Value)) == false)
            {
                throw new InvalidOperationException($"Duplicate Gacha ID detected: {pair.Key}");
            }
        }
        _list.AddRange(_dic.Values);
    }

    public void InitializeServer(List<GachaPVO> pvos)
    {
        foreach (var pvo in pvos)
        {
            ApplyPVO(pvo);
        }
    }

    public void ApplyPVO(GachaPVO pvo)
    {
        if (_dic.TryGetValue(pvo.id, out var gacha))
        {
            gacha.ApplyPVO(pvo);
        }
        else
        {
            Debug.Log($"Gacha with ID {pvo.id} not found.");
        }
    }

    public Gacha GetById(int id)
    {
        _dic.TryGetValue(id, out var gacha);
        return gacha;
    }

    public Gacha GetByIndex(int index)
    {
        if (index < 0 || index >= _list.Count)
        {
            return null;
        }

        return _list[index];
    }
}
