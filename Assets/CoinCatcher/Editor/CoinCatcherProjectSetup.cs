#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CoinCatcherProjectSetup
{
    private const string Folder = "Assets/CoinCatcher/Scenes";
    private const string ScenePath = Folder + "/CoinCatcher.unity";

    static CoinCatcherProjectSetup()
    {
        EditorApplication.delayCall += EnsureGameScene;
    }

    [MenuItem("Coin Catcher/Open Game Scene")]
    private static void OpenGameScene()
    {
        EnsureGameScene();
        EditorSceneManager.OpenScene(ScenePath);
    }

    private static void EnsureGameScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!AssetDatabase.IsValidFolder("Assets/CoinCatcher"))
            AssetDatabase.CreateFolder("Assets", "CoinCatcher");
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/CoinCatcher", "Scenes");

        if (!File.Exists(ScenePath))
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Coin Catcher Game").AddComponent<CoinCatcherBootstrap>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool found = false;
        foreach (EditorBuildSettingsScene item in scenes)
        {
            if (item.path == ScenePath)
            {
                item.enabled = true;
                found = true;
            }
        }
        if (!found) scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();

        if (!SceneManager.GetActiveScene().path.Equals(ScenePath))
            EditorSceneManager.OpenScene(ScenePath);
    }
}
#endif
