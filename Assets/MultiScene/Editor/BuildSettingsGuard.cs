using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class BuildSettingsGuard : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        var scenes = EditorBuildSettings.scenes;

        var bootstrap = scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .FirstOrDefault(path =>
            {
                var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);

                if (scene == null)
                    return false;

                return scene.GetComponentsInScene<MultiSceneLoader>();
            });

        if (string.IsNullOrEmpty(bootstrap))
        {
            throw new BuildFailedException("No enabled Bootstrap scene containing MultiSceneLoader was found in Build Settings");
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(bootstrap, true)
        };
    }
}

public static class SceneAssetExtensions
{
    public static bool GetComponentsInScene<T>(this SceneAsset asset)
        where T : Component
    {
        var path = AssetDatabase.GetAssetPath(asset);

        var scene = EditorSceneManager.OpenScene(
            path,
            OpenSceneMode.Additive);

        bool found = false;

        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.GetComponentInChildren<T>(true) != null)
            {
                found = true;
                break;
            }
        }

        EditorSceneManager.CloseScene(scene, true);

        return found;
    }
}