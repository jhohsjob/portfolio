using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/Attack")]
public class AttackEffect : ElementEffectDefinition
{
    public float amount = 30f;
    public override void Apply(IElementEffectTarget target) => target.AddAttack(amount);
}