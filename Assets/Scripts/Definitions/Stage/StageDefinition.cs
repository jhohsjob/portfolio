using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class BossSpawnEntry
{
    public MonsterDefinition boss;

    [Tooltip("이 페이즈가 시작된 뒤 소환까지의 시간(초). 전투가 진행 중일 때만 흐른다")]
    [Min(0f)]
    public float delay = 5f;
}

[Serializable]
public class MapPhase
{
    [Tooltip("다음 페이즈로 넘어가기까지의 웨이브 수. 0 이하면 이 페이즈를 유지")]
    public int waveCount = -1;
    [Min(0)]
    public int spawnCount = 1;
    [Min(0.1f)]
    public float respawnTime = 3f;

    public SpawnDefinition spawnDefinition;

    [Header("지정 스폰 (보스)")]
    public List<BossSpawnEntry> bosses = new();
}

[CreateAssetMenu(menuName = "GameDefinition/StageDefinition")]
public class StageDefinition : DefinitionBase
{
    public string stageName;
    public StageClearCondition stageClearCondition;

    [Header("맵")]
    public Transform map;
    public List<MapPhase> phases = new();
}
