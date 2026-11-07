using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public sealed class MultiSceneLoader : MonoBehaviour
{
    [SerializeField]
    private MultiSceneAsset asset;

    [SerializeField]
    private bool loadOnStart = true;

    private readonly List<AsyncOperationHandle<SceneInstance>>
        handles = new();

    public static bool IsReady { get; private set; }

    public MultiSceneAsset Asset => asset;

    private IEnumerator Start()
    {
        if (!loadOnStart)
            yield break;

        yield return LoadScenes();
    }
    public IEnumerator LoadScenes()
    {
        IsReady = false;

        if (asset == null)
        {
            Debug.LogError("MultiSceneLoader has no asset assigned", this);
            yield break;
        }

        foreach (var entry in asset.Scenes)
        {
            if (entry.sceneReference == null ||
                !entry.sceneReference.RuntimeKeyIsValid())
            {
                Debug.LogError("Invalid scene reference in MultiSceneAsset");
                continue;
            }

            string scenePath = entry.scenePath;

            // Check whether this scene is already loaded
            bool alreadyLoaded = false;

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var loadedScene =
                    SceneManager.GetSceneAt(i);

                if (loadedScene.isLoaded &&
                    loadedScene.path == scenePath)
                {
                    alreadyLoaded = true;
                    break;
                }
            }

            if (alreadyLoaded)
            {
                continue;
            }

            var handle = entry.sceneReference.LoadSceneAsync(
                LoadSceneMode.Additive,
                activateOnLoad: true);

            handles.Add(handle);

            yield return handle;

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load scene: {scenePath}");
            }
        }

        CrossSceneRegistry.Rebuild();

        IsReady = true;
    }


    private void OnDestroy()
    {
        IsReady = false;
    }
}