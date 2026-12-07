using SerializableDictionary.Scripts;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "GameTable/ElementSkillDefinitionTable")]
public class ElementSkillDefinitionTable : IdSyncTable
{
    [SerializeField]
    private SerializableDictionary<int, ElementSkillDefinition> _table;
    public Dictionary<int, ElementSkillDefinition> table => _table.Dictionary;
}