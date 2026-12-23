using UnityEngine;


/// <summary> 궤도 투사체. fireCount는 동시에 유지할 수 있는 개수(슬롯 수)이며 사용 1회에 한 발을 채운다 </summary>
public class Skill02 : Skill
{
    private ActorProjectile[] _slot;
    private float[] _slotAngles;

    protected override int VolleyCount => 1;

    public override void Init(ActorBase actor, SkillData data, IBattleEnvironment env)
    {
        base.Init(actor, data, env);

        int count = Mathf.Max(1, _fireCount);

        _slot = new ActorProjectile[count];

        _slotAngles = new float[count];
        float angleStep = Mathf.PI * 2f / count;
        for (int i = 0; i < count; i++)
        {
            _slotAngles[i] = angleStep * i;
        }
    }

    // 빈 슬롯이 있을 때만 사용할 수 있고, 쿨타임도 그때만 줄어든다
    protected override bool CanUseExtra() => HasEmptySlot();
    protected override bool IsCooldownTicking() => HasEmptySlot();

    private bool HasEmptySlot() => _slot != null && System.Array.FindIndex(_slot, p => p == null) >= 0;

    protected override void Fire(int volleyIndex)
    {
        int index = System.Array.FindIndex(_slot, p => p == null);
        if (index < 0)
        {
            return;
        }

        var projectile = SpawnProjectile(0);
        if (projectile == null)
        {
            return;
        }

        if (projectile.moveBehaviour is OrbitMove orbit)
        {
            orbit.Setup(_actor.transform, 1f, _slotAngles[index], 1f);
        }
        projectile.Shot(_actor);
        projectile.state.onStateChanged += (state) =>
        {
            if (state.HasFlag(ActorState.Die))
            {
                _slot[index] = null;
            }
        };

        _slot[index] = projectile;
    }
}
