using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/HpHeal")]
public class HpHealEffect : ElementEffectDefinition
{
    public float amount = 200f;
    public override void Apply(IElementEffectTarget target) => target.Heal(amount);
}