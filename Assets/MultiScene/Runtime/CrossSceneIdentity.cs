using UnityEngine;

[AddComponentMenu("")]
[DisallowMultipleComponent]
public sealed class CrossSceneIdentity : MonoBehaviour
{
    [SerializeField]
    private string key;

    public string Key => key;

    private void OnEnable()
    {
        hideFlags = HideFlags.HideInInspector;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(key))
        {
            key = System.Guid.NewGuid().ToString("N");

            UnityEditor.EditorUtility.SetDirty(this);
        }

        if (hideFlags != HideFlags.HideInInspector)
            hideFlags = HideFlags.HideInInspector;
    }
#endif

    public Object GetTarget(System.Type type)
    {
        if (type == typeof(GameObject))
            return gameObject;

        if (type == typeof(Transform))
            return transform;

        return GetComponent(type);
    }
}