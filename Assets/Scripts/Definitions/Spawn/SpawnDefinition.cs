using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/SpawnDefinition")]
public class SpawnDefinition : ScriptableObject
{
    [Serializable]
    public class DropItemEntry
    {
        public DropItemDefinition dropItem;
        public int spawnRate;

        public int id => dropItem != null ? dropItem.Id : 0;
    }

    [Serializable]
    public class EnemyEntry
    {
        [SerializeField, ReadOnly, Tooltip("자동 계산된 합계")]
        private int _dropItemRateSum;

        public MonsterDefinition monster;
        public int spawnRate;
        public List<DropItemEntry> dropItemEntries = new();

        public int id => monster != null ? monster.Id : 0;

        public void CalculateSum()
        {
            _dropItemRateSum = 0;

            if (dropItemEntries == null)
            {
                return;
            }

            foreach (var dropItem in dropItemEntries)
            {
                _dropItemRateSum += dropItem.spawnRate;
            }
        }
    }
    
    [SerializeField, ReadOnly, Tooltip("자동 계산된 합계")]
    private int _enemyRateSum;

    public List<EnemyEntry> enemyEntries = new();

    private void OnValidate()
    {
        _enemyRateSum = 0;

        if (enemyEntries == null)
        {
            return;
        }

        foreach (var enemyEntry in enemyEntries)
        {
            if (enemyEntry.monster == null)
            {
                Debug.LogWarning($"[{name}] EnemyEntry에 monster가 비어 있습니다.", this);
            }

            if (enemyEntry.dropItemEntries != null)
            {
                foreach (var drop in enemyEntry.dropItemEntries)
                {
                    if (drop.dropItem == null)
                    {
                        Debug.LogWarning($"[{name}] DropItemEntry에 dropItem이 비어 있습니다.", this);
                    }
                }
            }

            enemyEntry.CalculateSum();

            _enemyRateSum += enemyEntry.spawnRate;
        }
    }
}