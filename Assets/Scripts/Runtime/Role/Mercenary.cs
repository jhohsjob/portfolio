using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class Mercenary : Role<MercenaryDefinition>
{
    public override LocalizationTable localTable => LocalizationTable.MercenaryTable;

    public List<SkillData> skillDataList = new();

    public ElementSkillSet elementSkillSet => _def.elementSkillSet;

    public float dashSpeed => 0.2f;
    public int dashCount => _def.dashCount;
    public float dashCooldown => _def.dashCooldown;
    public Sprite icon => _def.icon;

    private MercenaryPVO _pvo;

    public override int level => _pvo != null ? _pvo.level : 1;
    public override int grade => _pvo != null ? _pvo.grade : 0;
    public int shardCount => _pvo != null ? _pvo.shardCount : 0;

    public bool isOwned => _pvo?.isOwned ?? false;

    public Mercenary(MercenaryDefinition def) : base(def)
    {
        foreach (var skillDefinition in _def.skillTreeDefinition.skillDefinitions)
        {
            skillDataList.Add(new SkillData(skillDefinition));
        }

        if (skillDataList.Count > 0)
        {
            skillDataList.Last().lastData = true;
        }
    }

    public void ApplyPVO(MercenaryPVO pvo)
    {
        _pvo = new MercenaryPVO(pvo);

        _stat.SetLevel(_pvo.level);
    }
}