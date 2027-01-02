public static class EventName
{
    public static readonly string BattleStatus = "BattleStatus";
    public static readonly string EnemyDieEnd = "EnemyDieEnd";
    public static readonly string AddElement = "AddElement";

    public static readonly string HpBarConnection = "HpBarConnection";
    public static readonly string HpBarDisconnection = "HpBarDisconnection";

    public static readonly string DebugStageClear = "DebugStageClear";
    public static readonly string DebugAddElement = "DebugAddElement";

    public static readonly string UpdateUserPvo = "PVOUpdateUser";

    public static readonly string SynergyActivated = "SynergyActivated";

    public static readonly string ElementSkillPreview = "ElementSkillPreview";
    public static readonly string BossSpawned = "BossSpawned";

    public static readonly string WaveStarting = "WaveStarting";

#if DEBUG_MODE
    public static readonly string DebugKillAll = "DebugKillAll";
    public static readonly string DebugSpawnBoss = "DebugSpawnBoss";
    public static readonly string DebugBossHalfHp = "DebugBossHalfHp";
    public static readonly string DebugNextMapLevel = "DebugNextMapLevel";
#endif
}
