using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/MaxHp")]
public class MaxHpEffect : ElementEffectDefinition
{
    public float amount = 100f;
    public override void Apply(IElementEffectTarget target) => target.AddMaxHp(amount);
}