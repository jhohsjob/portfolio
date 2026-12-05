using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/ElementEffect/DashTrail")]
public class DashTrailEffect : ElementEffectDefinition
{
    public ProjectileDefinition zone;   // GroundZone 이동 타입의 투사체
    public override void Apply(IElementEffectTarget target) => target.EnableDashTrail(zone.Id);
}