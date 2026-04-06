using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class MissingScriptFinder : EditorWindow
{
    [MenuItem("Tools/Find Missing Scripts")]
    public static void ShowWindow()
    {
        GetWindow(typeof(MissingScriptFinder), false, "Missing Scripts Finder");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Scan Scene & Prefabs"))
        {
            FindMissingScripts();
        }
    }

    private static void FindMissingScripts()
    {
        int goCount = 0, missingCount = 0;

        // Scan all GameObjects in the scene
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject g in allObjects)
        {
            // Skip assets, only scene objects
            if (EditorUtility.IsPersistent(g)) continue;

            goCount++;
            Component[] components = g.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] == null)
                {
                    Debug.LogWarning($"Missing script on GameObject: {GetFullPath(g)}", g);
                    missingCount++;
                }
            }
        }

        // Scan all prefabs in the project
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Component[] components = prefab.GetComponentsInChildren<Component>(true);
            foreach (Component c in components)
            {
                if (c == null)
                {
                    Debug.LogWarning($"Missing script in prefab: {path} -> {GetFullPath(c?.gameObject ?? prefab)}");
                    missingCount++;
                }
            }
        }

        Debug.Log($"Scan finished. GameObjects checked: {goCount}, Missing scripts found: {missingCount}");
    }

    private static string GetFullPath(GameObject go)
    {
        string path = go.name;
        Transform current = go.transform;
        while (current.parent != null)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }
        return path;
    }
}
