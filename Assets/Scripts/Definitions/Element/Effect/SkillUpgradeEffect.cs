using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/SkillUpgrade")]
public class SkillUpgradeEffect : ElementEffectDefinition
{
    public int steps = 1;
    public override void Apply(IElementEffectTarget target) => target.UpgradeSkill(steps);
}