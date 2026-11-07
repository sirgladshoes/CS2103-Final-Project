using System;
using UnityEngine;

[Serializable]
public sealed class CrossSceneReference<T>
    where T : UnityEngine.Object
{
    [SerializeField]
    private string key;

#if UNITY_EDITOR
    [SerializeField, HideInInspector]
    private string globalObjectId;
#endif

    public string Key => key;

    public bool IsAssigned => !string.IsNullOrEmpty(key);

    public T Value
    {
        get
        {
            if (string.IsNullOrEmpty(key))
                return null;

            return CrossSceneRegistry.Resolve<T>(key);
        }
    }

    public static implicit operator T(CrossSceneReference<T> reference)
    {
        return reference?.Value;
    }

    public override string ToString()
    {
        return IsAssigned ? key : "Unassigned";
    }
}