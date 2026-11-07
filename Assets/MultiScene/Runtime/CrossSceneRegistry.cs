using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CrossSceneRegistry
{
    private static readonly Dictionary<string, CrossSceneIdentity> Identities = new();

    private static bool dirty = true;

    public static void MarkDirty()
    {
        dirty = true;
    }

    public static void Rebuild()
    {
        Identities.Clear();

        var identities =
            Resources.FindObjectsOfTypeAll<CrossSceneIdentity>();

        foreach (var identity in identities)
        {
            if (identity == null)
                continue;

            if (!identity.gameObject.scene.IsValid())
                continue;

            if (!identity.gameObject.scene.isLoaded)
                continue;

            if (string.IsNullOrEmpty(identity.Key))
                continue;

            Identities[identity.Key] = identity;
        }

        dirty = false;
    }

    public static T Resolve<T>(string key)
        where T : Object
    {
        if (string.IsNullOrEmpty(key))
            return null;

        if (dirty)
            Rebuild();

        if (!Identities.TryGetValue(key, out var identity))
            return null;

        if (identity == null)
        {
            dirty = true;
            return null;
        }

        return identity.GetTarget(typeof(T)) as T;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        Identities.Clear();
        dirty = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    [RuntimeInitializeOnLoadMethod(
    RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RebuildAfterSceneLoad()
    {
        Rebuild();
    }

    private static void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        dirty = true;
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        dirty = true;
    }
}