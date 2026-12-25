using UnityEngine;


public class ActorProjectile : Actor<Projectile>
{
    private ActorBase _owner;

    private bool _beHitDie;
    private float _power;

    public override string physicsLayer => PhysicsLayers.Projectile;

    public override void Init(Projectile role)
    {
        base.Init(role);

        distance = role.distance;
        _beHitDie = role.beHitDie;
        _power = role.power;
    }

    public void Shot(ActorBase owner, Vector3? direction = null)
    {
        _owner = owner;
        team = owner.team;
        dir = direction ?? owner.muzzleDir;

        _state.SetState(ActorState.Move);
    }

    protected override void OnBodyTriggerEnter(Body other)
    {
        var target = other.actor;
        if (target == null || target is ActorProjectile) // 투사체끼리는 무시
        {
            return;
        }

        if (target.team != team && target.team != Team.None)
        {
            DamageResult result = CalculateDamage(target);
            target.BeHit(result.damage);

            if (_beHitDie == true)
            {
                _state.SetState(ActorState.Die);
            }
        }
    }

    private DamageResult CalculateDamage(ActorBase target)
    {
        DamageRequest request = new DamageRequest(_owner.stat, target.stat, _power);

        return DamageCalculator.Calculate(request);
    }
}
