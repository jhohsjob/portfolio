using System;
using System.Collections.Generic;


public class StageCatalog
{
    /// <summary>
    /// key : stage Id
    /// value : stage
    /// </summary>
    private readonly Dictionary<int, Stage> _dic = new();
    private readonly List<Stage> _list = new();
    public IReadOnlyList<Stage> list => _list;
    public int count => _list.Count;

    public void Setup(Dictionary<int, StageDefinition> stageDefinitions)
    {
        _dic.Clear();
        _list.Clear();

        foreach (var pair in stageDefinitions)
        {
            if (_dic.TryAdd(pair.Key, new Stage(pair.Value)) == false)
            {
                throw new InvalidOperationException($"Duplicate Stage ID detected: {pair.Key}");
            }
        }
        _list.AddRange(_dic.Values);
    }

    public Stage GetByIndex(int index)
    {
        if (index < 0 || index >= _list.Count)
        {
            return null;
        }

        return _list[index];
    }

    public Stage GetById(int id)
    {
        _dic.TryGetValue(id, out var stage);
        return stage;
    }

    public int GetIndexById(int id)
    {
        return _list.FindIndex(x => x.id == id);
    }

    public int CalcIndex(int index)
    {
        if (index < 0)
        {
            index = 0;
        }
        if (index >= _list.Count)
        {
            index = _list.Count - 1;
        }

        return index;
    }
}
