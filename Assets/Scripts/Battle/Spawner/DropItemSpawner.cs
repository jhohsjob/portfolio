using System;
using System.Collections.Generic;
using UnityEngine;


public class DropItemSpawner : MonoBehaviour
{
    private IActorSpawner _actorSpawner;

    private DropItemCatalog _dropItems;

    private List<ActorBase> _dropItemActorList = new ();

    public void Init(IActorSpawner actorSpawner, DropItemCatalog dropItems)
    {
        _actorSpawner = actorSpawner;

        _dropItems = dropItems;
    }

    public void Spawn(Enemy enemy, Action<ActorBase> onDied)
    {
        var roleId = GetDropItemRoleId(enemy.spawnDefinition, enemy.roleId);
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

    private static List<SpawnDefinition.DropItemEntry> FindDrops(SpawnDefinition definition, int monsterRoleId)
    {
        if (definition == null)
        {
            return null;
        }

        return definition.enemyEntries.Find(x => x.monster != null && x.id == monsterRoleId)?.dropItemEntries;
    }

    private int GetDropItemRoleId(SpawnDefinition definition, int roleId)
    {
        var dropItemEntries = FindDrops(definition, roleId);
        if (dropItemEntries == null)
        {
            return -1;
        }

        int totalRate = 0;
        foreach (var info in dropItemEntries)
        {
            totalRate += info.spawnRate;
        }

        var rnd = UnityEngine.Random.Range(0, totalRate);
        var id = 0;

        for (int i = 0; i < dropItemEntries.Count; i++)
        {
            if (dropItemEntries[i].spawnRate > rnd)
            {
                id = dropItemEntries[i].id;
                break;
            }

            rnd -= dropItemEntries[i].spawnRate;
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

    public Transform GetNearestDrop(Vector3 origin, float radius)
    {
        Transform nearest = null;
        float minDist = radius * radius;

        foreach (var drop in _dropItemActorList)
        {
            if (drop == null)
            {
                continue;
            }

            float dist = (drop.transform.position - origin).sqrMagnitude;
            if (dist <= minDist)
            {
                minDist = dist;
                nearest = drop.transform;
            }
        }

        return nearest;
    }

    /// <summary> 몬스터의 드롭 중 가장 비중이 큰 속성. minRatio 미만이면 None </summary>
    public ElementType GetDominantElement(SpawnDefinition definition, int monsterRoleId, float minRatio = 0.4f)
    {
        var entries = FindDrops(definition, monsterRoleId);
        if (entries == null)
        {
            return ElementType.None;
        }

        int total = 0;
        int bestRate = 0;
        ElementType best = ElementType.None;

        foreach (var entry in entries)
        {
            total += entry.spawnRate;

            if (_dropItems.GetDropItemById(entry.id) is DropItemElement element && entry.spawnRate > bestRate)
            {
                bestRate = entry.spawnRate;
                best = element.elementType;
            }
        }

        return total > 0 && (float)bestRate / total >= minRatio ? best : ElementType.None;
    }
}
