using SerializableDictionary.Scripts;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "GameTable/ElementDefinitionTable")]
public class ElementDefinitionTable : IdSyncTable
{
    [SerializeField]
    private SerializableDictionary<int, ElementDefinition> _table;
    public Dictionary<int, ElementDefinition> table => _table.Dictionary;
}