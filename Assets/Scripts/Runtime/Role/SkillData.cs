using System;
using UnityEngine;


public class SkillData
{
    protected SkillDefinition _data;

    public int id => _data.id;
    public LocalizationTable localTable => LocalizationTable.SkillTable;
    public string name => LocalizationHelper.GetLocalizedString(localTable, _data.GetNameKey());
    public string description => LocalizationHelper.GetLocalizedString(localTable, _data.GetDescKey());
    public Sprite icon => _data.icon;

    public int fireCount => _data.fireCount;
    public int multiShotCount => _data.multiShotCount;
    public float spreadAngle => _data.spreadAngle;
    public float shotDelay => _data.shotDelay;
    public float reloadTime => _data.reloadTime;
    public ProjectileDefinition[] projectileData => _data.projectileData;

    public float windupTime => _data.windupTime;
    public float recoverTime => _data.recoverTime;
    public float windupScale => _data.windupScale;
    public float range => _data.range;
    public float minRange => _data.minRange;
    public SkillAimMode aimMode => _data.aimMode;
    public float angleOffset => _data.angleOffset;
    public float areaRadius => _data.areaRadius;
    public float areaDamageMultiplier => _data.areaDamageMultiplier;
    public float chargeSpeed => _data.chargeSpeed;
    public float chargeOvershoot => _data.chargeOvershoot;

    public Type behaviourType => _data.behaviourType;

    public bool lastData;

    public SkillData(SkillDefinition data)
    {
        _data = data;
        lastData = false;
    }
}
