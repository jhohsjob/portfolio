using System;
using UnityEngine;


public static class SkillFactory
{
    /// <summary> 타입이 없거나 Skill이 아니면 기본 Skill(단발 발사)을 만든다 </summary>
    public static Skill Create(Type type, string debugName = null)
    {
        if (type == null || typeof(Skill).IsAssignableFrom(type) == false)
        {
            Debug.LogWarning($"[SkillFactory] '{debugName}' 스킬의 Behaviour Script가 없거나 Skill이 아닙니다. 기본 Skill(단발 발사)로 대체합니다.");
            return new Skill();
        }

        return (Skill)Activator.CreateInstance(type);
    }
}
