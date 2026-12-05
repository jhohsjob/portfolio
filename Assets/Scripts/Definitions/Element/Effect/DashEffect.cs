using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/Dash")]
public class DashEffect : ElementEffectDefinition
{
    public float distance;
    public int count;

    public override void Apply(IElementEffectTarget target)
    {
        if (distance != 0f) target.AddDashDistance(distance);
        if (count != 0) target.AddDashCount(count);
    }
}