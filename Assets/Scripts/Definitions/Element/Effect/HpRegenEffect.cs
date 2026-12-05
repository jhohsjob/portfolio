using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/HpRegen")]
public class HpRegenEffect : ElementEffectDefinition
{
    public float perSecond = 10f;
    public override void Apply(IElementEffectTarget target) => target.AddHpRegen(perSecond);
}