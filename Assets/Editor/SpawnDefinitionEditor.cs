using UnityEditor;


[CustomEditor(typeof(SpawnDefinition))]
public class SpawnDefinitionEditor : Editor
{
    private SerializedProperty _enemyRateSum;
    private SerializedProperty _enemyEntries;

    private void OnEnable()
    {
        _enemyRateSum = serializedObject.FindProperty("_enemyRateSum");
        _enemyEntries = serializedObject.FindProperty("enemyEntries");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.PropertyField(_enemyRateSum);
        }

        EditorGUILayout.PropertyField(_enemyEntries, true);

        serializedObject.ApplyModifiedProperties();
    }
}