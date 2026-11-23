using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor only. When a prefab is dropped into the scene, it goes into its group by the start of its name,
/// and the gameplay ones are moved to z = 0, the plane where the submarine plays.
/// It only acts when the object is created, so it can still be moved by hand afterwards.
/// </summary>
[InitializeOnLoad]
public static class SnapToPlayPlane
{
    // Start of the name, group in the scene and whether it goes to z = 0
    static readonly (string prefix, string group, bool toPlayPlane)[] rules =
    {
        ("PU_", "Gameplay/PowerUps", true),
        ("ENM_", "Gameplay/Enemies", true),
        ("HAZ_", "Gameplay/Hazards", true),
        ("SYS_Checkpoint", "Gameplay/Checkpoints", true),
        ("SYS_EnemySpawner", "Gameplay/EnemySpawners", true),
        ("SYS_TutorialSign", "Environment/TutorialSigns", false),
        ("ENV_", "Environment/Decoration", false),
    };

    static SnapToPlayPlane()
    {
        ObjectChangeEvents.changesPublished += ProcessChanges;
    }

    static void ProcessChanges(ref ObjectChangeEventStream stream)
    {
        for (int i = 0; i < stream.length; i++)
        {
            if (stream.GetEventType(i) != ObjectChangeKind.CreateGameObjectHierarchy) continue;

            stream.GetCreateGameObjectHierarchyEvent(i, out var created);
            GameObject go = EditorUtility.EntityIdToObject(created.entityId) as GameObject;
            if (go != null) ProcessPlacement(go);
        }
    }

    static void ProcessPlacement(GameObject go)
    {
        foreach (var rule in rules)
        {
            if (!go.name.StartsWith(rule.prefix)) continue;

            if (rule.toPlayPlane)
            {
                Vector3 position = go.transform.position;
                go.transform.position = new Vector3(position.x, position.y, 0f);
            }

            // Only objects dropped at the root: if it was dropped onto a parent, that parent is kept
            Transform group = FindGroup(go.scene, rule.group);
            if (group != null && go.transform.parent == null) go.transform.SetParent(group, true);
            return;
        }
    }

    /// <summary>
    /// Finds a group like "Gameplay/PowerUps" in the scene, or null if the scene does not have it.
    /// </summary>
    static Transform FindGroup(Scene scene, string path)
    {
        string[] parts = path.Split('/');
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == parts[0]) return root.transform.Find(parts[1]);
        }
        return null;
    }
}
