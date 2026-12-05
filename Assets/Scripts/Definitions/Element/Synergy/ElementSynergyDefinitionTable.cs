using SerializableDictionary.Scripts;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "GameTable/ElementSynergyDefinitionTable")]
public class ElementSynergyDefinitionTable : IdSyncTable
{
    [SerializeField]
    private SerializableDictionary<int, ElementSynergyDefinition> _table;
    public Dictionary<int, ElementSynergyDefinition> table => _table.Dictionary;
}