using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/MercenaryDefinition")]
public class MercenaryDefinition : RoleDefinition
{
    public SkillTreeDefinition skillTreeDefinition;
    public ElementSkillSet elementSkillSet;
    public int dashCount;
    public float dashCooldown;
    public Sprite icon;

    public MercenaryAcquireDefinition acquire;
}

[System.Serializable]
public class MercenaryAcquireDefinition
{
    public MercenaryAcquireType type;
    public int value;
}