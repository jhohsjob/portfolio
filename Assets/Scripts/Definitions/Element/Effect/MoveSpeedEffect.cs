using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/MoveSpeed")]
public class MoveSpeedEffect : ElementEffectDefinition
{
    public float amount = 0.5f;
    public override void Apply(IElementEffectTarget target) => target.AddMoveSpeed(amount);
}