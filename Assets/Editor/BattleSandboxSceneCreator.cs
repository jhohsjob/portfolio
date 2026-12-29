using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;


public static class BattleSandboxSceneCreator
{
    private const string SourceName = "03.BattleScene";
    private const string TargetName = "90.BattleSandbox";

    [MenuItem("Tools/Battle Sandbox Scene")]
    public static void OpenOrCreate()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false)
        {
            return;
        }

        var existing = FindScenePath(TargetName);
        if (existing != null)
        {
            EditorSceneManager.OpenScene(existing);
            return;
        }

        var source = FindScenePath(SourceName);
        if (source == null)
        {
            Debug.LogError($"[BattleSandbox] {SourceName} 씬을 찾을 수 없습니다.");
            return;
        }

        var target = source.Replace(SourceName, TargetName);
        if (AssetDatabase.CopyAsset(source, target) == false)
        {
            Debug.LogError("[BattleSandbox] 씬 복사에 실패했습니다.");
            return;
        }

        var scene = EditorSceneManager.OpenScene(target);

        var sandbox = new GameObject("BattleSandbox").AddComponent<BattleSandbox>();
        sandbox.battleScene = Object.FindAnyObjectByType<BattleScene>();
        sandbox.mercenary = FindAll<MercenaryDefinition>().Where(x => x.skillTreeDefinition != null).OrderBy(x => x.Id).FirstOrDefault();
        sandbox.map = FindAll<StageDefinition>().OrderBy(x => x.name).Select(x => x.map).FirstOrDefault(x => x != null);
        sandbox.phases = new List<MapPhase>
        {
            new MapPhase
            {
                spawnDefinition = FindAll<SpawnDefinition>().FirstOrDefault(x => x.name == "Test"),
                bosses = FindAll<MonsterDefinition>()
                    .Where(x => x.grade == MonsterGrade.Boss)
                    .OrderBy(x => x.Id)
                    .Take(1)
                    .Select(x => new BossSpawnEntry { boss = x, delay = 1f })
                    .ToList(),
            },
        };
        sandbox.elements = FindAll<ElementDefinition>().OrderBy(x => x.Id).ToList();
        sandbox.synergies = FindAll<ElementSynergyDefinition>().OrderBy(x => x.Id).ToList();

        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = sandbox.gameObject;
    }

    private static string FindScenePath(string name)
    {
        return FindAll<SceneAsset>().Where(x => x.name == name).Select(AssetDatabase.GetAssetPath).FirstOrDefault();
    }

    private static IEnumerable<T> FindAll<T>() where T : Object
    {
        return AssetDatabase.FindAssets($"t:{typeof(T).Name}")
            .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(asset => asset != null);
    }
}
