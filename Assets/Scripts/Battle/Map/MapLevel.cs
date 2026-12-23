using System.Collections.Generic;


public class BossSpawnInfo
{
    public int roleId;
    public float delay;
}

public class MapLevel
{
    public int level;
    public int levelupCount;
    public int spawnCount;
    public float respawnTime;

    public SpawnDefinition spawnDefinition;

    public List<SpawnRuntimeInfo> spawnInfos = new();
    public List<BossSpawnInfo> bossSpawns = new();

    public int nextLevel;

    public MapLevel(MapLevelDefinition data, MapLevelDefinition nextData)
    {
        level = data.level;
        levelupCount = data.levelupCount;
        spawnCount = data.spawnCount;
        respawnTime = data.respawnTime;
        spawnDefinition = data.spawnDefinition;

        nextLevel = nextData == null ? -1 : nextData.level;

        BuildRuntimeSpawnInfos();
        BuildBossSpawns(data);
    }

    private void BuildRuntimeSpawnInfos()
    {
        spawnInfos.Clear();

        if (spawnDefinition == null)
        {
            return;
        }

        foreach (var enemyEntry in spawnDefinition.enemyEntries)
        {
            if (enemyEntry.monster == null)
            {
                continue;
            }

            var runtimeInfo = new SpawnRuntimeInfo(enemyEntry);
            spawnInfos.Add(runtimeInfo);
        }
    }

    private void BuildBossSpawns(MapLevelDefinition data)
    {
        bossSpawns.Clear();

        if (data.bosses == null)
        {
            return;
        }

        foreach (var entry in data.bosses)
        {
            if (entry == null || entry.boss == null)
            {
                continue;
            }

            bossSpawns.Add(new BossSpawnInfo { roleId = entry.boss.Id, delay = entry.delay });
        }
    }
}
