using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/DashRefill")]
public class DashRefillEffect : ElementEffectDefinition
{
    public override void Apply(IElementEffectTarget target) => target.RefillDash();
}