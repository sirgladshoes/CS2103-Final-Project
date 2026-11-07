using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;

[InitializeOnLoad]
public static class MultiSceneEditorAutomation
{
    private static bool syncing;

    static MultiSceneEditorAutomation()
    {
        EditorSceneManager.sceneOpened += OnSceneOpened;
        EditorSceneManager.sceneClosed += OnSceneClosed;

        EditorApplication.delayCall += Refresh;
    }

    private static void OnSceneOpened(
        Scene scene,
        OpenSceneMode mode)
    {
        if (syncing)
            return;

        EditorApplication.delayCall += Refresh;
    }

    private static void OnSceneClosed(Scene scene)
    {
        CrossSceneRegistry.MarkDirty();
    }

    public static void Refresh()
    {
        if (syncing || EditorApplication.isPlaying)
            return;

        var loader = FindLoader();

        if (loader == null || loader.Asset == null)
            return;

        SyncScenes(loader.Asset);
    }

    private static MultiSceneLoader FindLoader()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);

            if (!scene.isLoaded)
                continue;

            foreach (var root in scene.GetRootGameObjects())
            {
                var loader = root.GetComponentInChildren<MultiSceneLoader>(true);

                if (loader != null)
                    return loader;
            }
        }

        return null;
    }

    private static void SyncScenes(MultiSceneAsset asset)
    {
        syncing = true;

        try
        {
            var desiredPaths = asset.Scenes
                .Where(e => e.sceneAsset != null)
                .Select(e => AssetDatabase.GetAssetPath(e.sceneAsset))
                .Where(p => !string.IsNullOrEmpty(p))
                .ToHashSet();

            var loader = FindLoader();

            if (loader == null)
                return;

            var bootstrapPath =
                loader.gameObject.scene.path;

            // Close scenes no longer present in the asset
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                var scene = SceneManager.GetSceneAt(i);

                if (!scene.isLoaded)
                    continue;

                if (scene.path == bootstrapPath)
                    continue;

                if (!desiredPaths.Contains(scene.path))
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }

            // Open missing scenes
            foreach (var path in desiredPaths)
            {
                bool alreadyLoaded = false;

                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    var scene = SceneManager.GetSceneAt(i);

                    if (scene.isLoaded && scene.path == path)
                    {
                        alreadyLoaded = true;
                        break;
                    }
                }

                if (!alreadyLoaded)
                {
                    EditorSceneManager.OpenScene(
                        path,
                        OpenSceneMode.Additive);
                }
            }

            CrossSceneRegistry.MarkDirty();
            CrossSceneRegistry.Rebuild();
        }
        finally
        {
            syncing = false;
        }
    }
}