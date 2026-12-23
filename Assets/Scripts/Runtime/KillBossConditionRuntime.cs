public class KillBossConditionRuntime : StageClearConditionRuntime
{
    private readonly int _bossId;

    public KillBossConditionRuntime(int bossId)
    {
        _bossId = bossId;
    }

    public override void Init()
    {
        Unsubscribe();
        Subscribe();
    }

    protected override void RaiseCleared()
    {
        Unsubscribe();

        base.RaiseCleared();
    }

    public override void Dispose()
    {
        Unsubscribe();

        base.Dispose();
    }

    private void Subscribe()
    {
        EventHelper.AddEventListener(EventName.EnemyDieEnd, OnEnemyDie);
        EventHelper.AddEventListener(EventName.DebugStageClear, OnDebugClear);
    }

    private void Unsubscribe()
    {
        EventHelper.RemoveEventListener(EventName.EnemyDieEnd, OnEnemyDie);
        EventHelper.RemoveEventListener(EventName.DebugStageClear, OnDebugClear);
    }

    private void OnEnemyDie(object sender, object param)
    {
        if (param is not Enemy enemy || enemy.grade != MonsterGrade.Boss)
        {
            return;
        }

        if (_bossId != 0 && enemy.roleId != _bossId)
        {
            return;
        }

        RaiseCleared();
    }

    private void OnDebugClear(object sender, object param)
    {
        RaiseCleared();
    }
}
