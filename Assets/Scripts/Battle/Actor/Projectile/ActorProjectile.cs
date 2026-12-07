using UnityEngine;


public class ActorProjectile : Actor<Projectile>
{
    private ActorBase _owner;

    private bool _beHitDie;
    private float _power;
    private float _basePower;

    public override void Init(Projectile role)
    {
        base.Init(role);

        distance = role.distance;
        _beHitDie = role.beHitDie;
        _basePower = role.power;
        _power = _basePower;
    }

    public void Shot(ActorBase owner, Vector3? direction = null, float powerScale = 1f)
    {
        _owner = owner;
        team = owner.team;
        dir = direction ?? owner.muzzleDir;
        _power = _basePower * powerScale;

        _state.SetState(ActorState.Move);
    }

    protected override void OnBodyTriggerEnter(Body other)
    {
        var target = other.actor;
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