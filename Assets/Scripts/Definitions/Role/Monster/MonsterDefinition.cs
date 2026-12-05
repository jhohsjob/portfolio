using UnityEngine;


[CreateAssetMenu(menuName = "GameDefinition/MonsterDefinition")]
public class MonsterDefinition : RoleDefinition
{
    [Min(1)]
    public int dropCount = 1;
}
