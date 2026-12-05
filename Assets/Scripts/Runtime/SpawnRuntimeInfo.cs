using System.Collections.Generic;


public class SpawnRuntimeInfo
{
    public int roleId;
    public int spawnRate;

    public List<int> dropItemRoleIds = new();
    public List<int> dropItemRates = new();

    public int dropRateSum;

    public SpawnRuntimeInfo(SpawnDefinition.EnemyEntry source)
    {
        roleId = source.id;
        spawnRate = source.spawnRate;

        dropRateSum = 0;

        if (source.dropItemEntries != null)
        {
            foreach (var item in source.dropItemEntries)
            {
                dropItemRoleIds.Add(item.id);
                dropItemRates.Add(item.spawnRate);

                dropRateSum += item.spawnRate;
            }
        }
    }
}