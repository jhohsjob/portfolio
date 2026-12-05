using UnityEngine;


[CreateAssetMenu(menuName = "Reward/Mercenary")]
public class MercenaryReward : RewardBase
{
    public MercenaryDefinition mercenary;

    public int mercenaryId => mercenary != null ? mercenary.Id : 0;

}