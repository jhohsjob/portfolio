using System;
using System.Collections.Generic;
using UnityEngine;


public class DropItemSpawner : MonoBehaviour
{
    private struct DropInfo
    {
        public int roleId;
        public int rate;
    }

    private IActorSpawner _actorSpawner;

    private DropItemCatalog _dropItems;

    private Dictionary<int, Dictionary<int, List<DropInfo>>> _dropItemEntryDic = new();

    private List<ActorBase> _dropItemActorList = new ();

    public void Init(IActorSpawner actorSpawner, DropItemCatalog dropItems)
    {
        _actorSpawner = actorSpawner;

        _dropItems = dropItems;
    }

    public void SetSpawnList(MapLevel mapLevel)
    {
        if (_dropItemEntryDic.ContainsKey(mapLevel.level))
        {
            return;
        }

        var dic = new Dictionary<int, List<DropInfo>>();

        foreach (var enemyEntry in mapLevel.spawnDefinition.enemyEntries)
        {
            if (enemyEntry.monster == null)
            {
                continue;
            }

            var list = new List<DropInfo>();
            if (enemyEntry.dropItemEntries != null)
            {
                foreach (var drop in enemyEntry.dropItemEntries)
                {
                    if (drop.dropItem == null)
                    {
                        continue;
                    }

                    list.Add(new DropInfo { roleId = drop.id, rate = drop.spawnRate });
                }
            }

            dic[enemyEntry.id] = list;
        }

        _dropItemEntryDic[mapLevel.level] = dic;
    }

    public void Spawn(int mapLevel, Enemy enemy, Action<ActorBase> onDied)
    {
        var roleId = GetDropItemRoleId(mapLevel, enemy.roleId);
        var role = _dropItems.GetDropItemById(roleId);
        var position = enemy.diePos;

        ActorBase dropItem = null;
        switch (role)
        {
            case DropItemElement diElement:
                {
                    dropItem = _actorSpawner.Spawn<ActorDIElement, DIElementDefinition>(diElement, position);
                }
                break;

            case DropItemGold diGold:
                {
                    dropItem = _actorSpawner.Spawn<ActorDIGold, DIGoldDefinition>(diGold, position);
                }
                break;
        }

        if (dropItem != null)
        {
            dropItem.onDied += onDied;

            _dropItemActorList.Add(dropItem);
        }
    }

    public int GetDropItemRoleId(int mapLevel, int roleId)
    {
        if (_dropItemEntryDic.TryGetValue(mapLevel, out var enemyEntries) == false)
        {
            return -1;
        }

        if (enemyEntries.TryGetValue(roleId, out var dropItemEntries) == false)
        {
            return -1;
        }

        int totalRate = 0;
        foreach (var info in dropItemEntries)
        {
            totalRate += info.rate;
        }

        var rnd = UnityEngine.Random.Range(0, totalRate);
        var id = 0;

        for (int i = 0; i < dropItemEntries.Count; i++)
        {
            if (dropItemEntries[i].rate > rnd)
            {
                id = dropItemEntries[i].roleId;
                break;
            }

            rnd -= dropItemEntries[i].rate;
        }

        return id;
    }

    public void Return(ActorBase dropItem)
    {
        if (_dropItemActorList.Contains(dropItem) == false)
        {
            return;
        }

        _dropItemActorList.Remove(dropItem);
    }

    /// <summary> 몬스터의 드롭 중 가장 비중이 큰 속성. minRatio 미만이면 None </summary>
    public ElementType GetDominantElement(int mapLevel, int monsterRoleId, float minRatio = 0.4f)
    {
        if (_dropItemEntryDic.TryGetValue(mapLevel, out var enemyEntries) == false ||
            enemyEntries.TryGetValue(monsterRoleId, out var entries) == false)
        {
            return ElementType.None;
        }

        int total = 0;
        int bestRate = 0;
        ElementType best = ElementType.None;

        foreach (var entry in entries)
        {
            total += entry.rate;

            if (_dropItems.GetDropItemById(entry.roleId) is DropItemElement element && entry.rate  > bestRate)
            {
                bestRate = entry.rate;
                best = element.elementType;
            }
        }

        return total > 0 && (float)bestRate / total >= minRatio ? best : ElementType.None;
    }
}
