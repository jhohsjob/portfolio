using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/Stage/ClearCondition/KillBossCondition")]
public class KillBossCondition : StageClearCondition
{
    [Tooltip("처치해야 하는 보스의 몬스터 ID. 0이면 아무 보스나 처치하면 클리어")]
    public int bossId;

    public override StageClearConditionRuntime CreateRuntime()
    {
        return new KillBossConditionRuntime(bossId);
    }
}
