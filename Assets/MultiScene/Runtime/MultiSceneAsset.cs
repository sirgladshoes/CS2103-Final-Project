using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(
    fileName = "MultiScene",
    menuName = "Multi Scene/Multi Scene Asset")]
public sealed class MultiSceneAsset : ScriptableObject
{
    [Serializable]
    public sealed class SceneEntry
    {
        public string sceneGuid;
        public string scenePath;

        public AssetReference sceneReference;

#if UNITY_EDITOR
        public SceneAsset sceneAsset;
#endif
    }

    [SerializeField]
    private List<SceneEntry> scenes = new();

    public IReadOnlyList<SceneEntry> Scenes => scenes;

#if UNITY_EDITOR
    public void SetScenes(List<SceneEntry> newScenes)
    {
        scenes = newScenes;
        EditorUtility.SetDirty(this);
    }
#endif

#if UNITY_EDITOR
    public void SetScene(int index, SceneAsset scene)
    {
        if (index < 0 || index >= scenes.Count)
            return;

        var entry = scenes[index];

        entry.sceneAsset = scene;

        if (scene != null)
        {
            string path = AssetDatabase.GetAssetPath(scene);
            entry.sceneGuid = AssetDatabase.AssetPathToGUID(path);
            entry.scenePath = path;
            entry.sceneReference = new AssetReference(entry.sceneGuid);
        }
        else
        {
            entry.sceneGuid = string.Empty;
            entry.scenePath = string.Empty;
            entry.sceneReference = null;
        }

        EditorUtility.SetDirty(this);
    }
#endif
}