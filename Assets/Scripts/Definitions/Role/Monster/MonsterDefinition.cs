using System;
using System.Collections.Generic;
using UnityEngine;


public enum MonsterGrade
{
    Normal,
    Elite,
    Boss,
}

[Serializable]
public class MonsterSkillSlot
{
    public SkillDefinition skill;

    [Tooltip("사용 가능한 후보 중 선택될 가중치. 0이면 1로 취급")]
    [Min(0f)]
    public float weight = 1f;

    [Header("사용 가능한 체력 비율 구간 (페이즈)")]
    [Range(0f, 1f)]
    public float minHpRatio = 0f;
    [Tooltip("0이면 상한 없음(100%)으로 취급")]
    [Range(0f, 1f)]
    public float maxHpRatio = 1f;
}

[CreateAssetMenu(menuName = "GameDefinition/MonsterDefinition")]
public class MonsterDefinition : RoleDefinition
{
    [Min(1)]
    public int dropCount = 1;

    public MonsterGrade grade;

    [Tooltip("ChaseTarget 이동 시 목표와 유지할 거리. 원거리 몬스터는 스킬 사거리보다 작게 설정")]
    public float stopDistance = 0.5f;

    public List<MonsterSkillSlot> skills = new();
}
