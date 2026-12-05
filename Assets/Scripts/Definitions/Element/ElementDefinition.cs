using System;
using UnityEngine;


[Serializable]
public class ElementLevelDefinition
{
    [Min(1)]
    public int requiredCount = 5;               // 이 레벨에 도달하는 데 필요한 개수
    public ElementEffectDefinition[] effects;   // 도달 시 적용되는 효과
}

[CreateAssetMenu(menuName = "GameDefinition/ElementDefinition")]
public class ElementDefinition : DefinitionBase
{
    public ElementType elementType;

    // levels[0] = Lv.1 도달 조건/효과, 배열 길이 = 최대 레벨
    public ElementLevelDefinition[] levels;

    public int maxLevel => levels?.Length ?? 0;

    /// <summary> 현재 레벨에서 다음 레벨까지 필요한 개수. 최대 레벨이면 0 </summary>
    public int GetRequiredCount(int currentLevel)
    {
        return currentLevel >= 0 && currentLevel < maxLevel ? levels[currentLevel].requiredCount : 0;
    }

    /// <summary> level(1~maxLevel)에 도달했을 때의 정의 </summary>
    public ElementLevelDefinition GetLevel(int level)
    {
        return level >= 1 && level <= maxLevel ? levels[level - 1] : null;
    }
}