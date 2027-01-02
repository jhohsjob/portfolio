public readonly struct WaveInfo
{
    public readonly int nextWave;
    public readonly int totalWave; // 0이면 무한 웨이브

    public WaveInfo(int nextWave, int totalWave)
    {
        this.nextWave = nextWave;
        this.totalWave = totalWave;
    }
}

public class WaveConditionRuntime : StageClearConditionRuntime
{
    private readonly WaveClearMode _mode;
    private readonly int _clearWave;

    public WaveConditionRuntime(WaveClearMode mode, int clearWave)
    {
        _mode = mode;
        _clearWave = clearWave;
    }

    public override void Init()
    {
        Unsubscribe();
        EventHelper.AddEventListener(EventName.WaveStarting, OnWaveStarting);
        EventHelper.AddEventListener(EventName.DebugStageClear, OnDebugClear);
    }

    private void OnWaveStarting(object sender, object data)
    {
        if (data is not WaveInfo info) return;

        int target = _mode == WaveClearMode.AllWave ? info.totalWave : _clearWave;

        if (target > 0 && info.nextWave > target)
            Clear();
    }

    private void OnDebugClear(object sender, object data) => Clear();

    private void Clear()
    {
        Unsubscribe();
        RaiseCleared();
    }

    private void Unsubscribe()
    {
        EventHelper.RemoveEventListener(EventName.WaveStarting, OnWaveStarting);
        EventHelper.RemoveEventListener(EventName.DebugStageClear, OnDebugClear);
    }

    public override void Dispose()
    {
        Unsubscribe();
        base.Dispose();
    }
}