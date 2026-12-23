using System.Collections.Generic;


public class Monster : Role<MonsterDefinition>
{
    public override LocalizationTable localTable => LocalizationTable.MonsterTable;

    public MonsterGrade grade => _def.grade;
    public float stopDistance => _def.stopDistance;
    public IReadOnlyList<MonsterSkillSlot> skillSlots => _def.skills;

    public Monster(MonsterDefinition def) : base(def) { }
}
