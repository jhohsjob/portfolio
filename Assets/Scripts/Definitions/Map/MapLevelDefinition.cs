using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossSpawnEntry
{
    public MonsterDefinition boss;

    [Tooltip("이 맵 레벨이 시작된 뒤 소환까지의 시간(초). 전투가 진행 중일 때만 흐른다")]
    [Min(0f)]
    public float delay = 5f;
}

[CreateAssetMenu(menuName = "GameDefinition/MapLevelDefinition")]
public class MapLevelDefinition : ScriptableObject
{
    public string mlName;
    public int level;
    public int levelupCount;
    public int spawnCount;
    public float respawnTime;

    public SpawnDefinition spawnDefinition;

    [Header("지정 스폰 (보스)")]
    public List<BossSpawnEntry> bosses = new();
}
