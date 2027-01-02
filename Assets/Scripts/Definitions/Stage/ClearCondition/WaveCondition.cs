using UnityEngine;

public enum WaveClearMode { Count, AllWave }

[CreateAssetMenu(menuName = "GameDefinition/Stage/ClearCondition/WaveCondition")]
public class WaveCondition : StageClearCondition
{
    public WaveClearMode mode = WaveClearMode.Count;

    [Tooltip("Count 모드에서만 사용")]
    [Min(1)] public int clearWave = 10;

    public override StageClearConditionRuntime CreateRuntime()
        => new WaveConditionRuntime(mode, clearWave);
}