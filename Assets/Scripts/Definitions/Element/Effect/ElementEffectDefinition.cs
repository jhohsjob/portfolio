using UnityEngine;


public interface IElementEffectTarget
{
    void AddMoveSpeed(float value);
    void AddDashDistance(float value);
    void AddDashCount(int value);
    void AddMaxHp(float value);
    void AddAttack(float value);
    void UpgradeSkill(int steps);
    void AddHpRegen(float perSecond);
    void EnableDashTrail(int projectileId);
    void Heal(float amount);
    void RefillDash();
}

// 상태를 갖지 않는 SO. 같은 에셋을 여러 레벨/속성이 공유할 수 있다.
public abstract class ElementEffectDefinition : ScriptableObject
{
    public abstract void Apply(IElementEffectTarget target);
}