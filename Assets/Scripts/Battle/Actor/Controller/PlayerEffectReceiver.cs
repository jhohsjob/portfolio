using UnityEngine;


/// <summary>
/// 속성 효과(버프)를 받아 스탯/대시/스킬/체력에 반영한다. Player에서 분리된 IElementEffectTarget 구현체.
/// </summary>
public class PlayerEffectReceiver : IElementEffectTarget
{
    public sealed class Deps
    {
        public ActorStat stat;
        public HpState hpState;
        public DashAbility dash;
        public SkillController skill;
        public DashTrailSpawner dashTrail;
    }


    private readonly Deps _deps;

    private float _additionalMoveSpeed;
    private float _hpRegen;
    private float _regenTimer;

    public float additionalMoveSpeed => _additionalMoveSpeed;

    public PlayerEffectReceiver(Deps deps)
    {
        _deps = deps;
    }

    /// <summary> 호출 측에서 "행동 가능한 상태(생존 + 전투 진행 중)"일 때만 호출한다. </summary>
    public void UpdateRegen(float deltaTime)
    {
        if (_hpRegen <= 0f)
        {
            return;
        }

        _regenTimer += deltaTime;
        if (_regenTimer >= 1f)
        {
            _regenTimer -= 1f;
            _deps.hpState.Recovery(_hpRegen);
        }
    }

    #region IElementEffectTarget

    public void AddMoveSpeed(float value) => _additionalMoveSpeed += value;
    public void AddDashDistance(float value) => _deps.dash.AddDistance(value);
    public void AddDashCount(int value) => _deps.dash.AddMaxCount(value);
    public void AddMaxHp(float value) => _deps.hpState.AddMaxHp(value);
    public void AddAttack(float value) => _deps.stat.offensive.attack += value;
    public void UpgradeSkill(int steps) => _deps.skill.Upgrade(steps);
    public void AddHpRegen(float perSecond) => _hpRegen += perSecond;
    public void Heal(float amount) => _deps.hpState.Recovery(amount);
    public void RefillDash() => _deps.dash.Refill();

    public void EnableDashTrail(int projectileId) => _deps.dashTrail.Enable(projectileId);

    #endregion
}