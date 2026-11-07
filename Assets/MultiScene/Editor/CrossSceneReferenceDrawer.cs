using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomPropertyDrawer(typeof(CrossSceneReference<>), true)]
public sealed class CrossSceneReferenceDrawer : PropertyDrawer
{
    private Object GetCurrentObject(
        SerializedProperty key,
        SerializedProperty globalId,
        System.Type objectType)
    {
        Object currentObject = null;

        // Try resolving through Unity
        if (!string.IsNullOrEmpty(globalId.stringValue) &&
        GlobalObjectId.TryParse(
            globalId.stringValue,
            out var id))
        {
            currentObject =
                GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id);
        }

        // Try resolving through registry
        if (currentObject == null && !string.IsNullOrEmpty(key.stringValue))
        {
            var method = typeof(CrossSceneRegistry)
                .GetMethod("Resolve")
                .MakeGenericMethod(objectType);

            currentObject = method.Invoke(
                null,
                new object[] { key.stringValue }
            ) as Object;
        }
        return currentObject;
    }

    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
        var key = property.FindPropertyRelative("key");
        var globalId = property.FindPropertyRelative("globalObjectId");

        var objectType = fieldInfo.FieldType.GetGenericArguments()[0];

        Object currentObject = GetCurrentObject(key, globalId, objectType);

        if (!string.IsNullOrEmpty(key.stringValue) &&
        currentObject == null)
        {
            return EditorGUIUtility.singleLineHeight * 3 + 2;
        }

        return EditorGUIUtility.singleLineHeight;
    }

    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        var key = property.FindPropertyRelative("key");
        var globalId = property.FindPropertyRelative("globalObjectId");

        var objectType = fieldInfo.FieldType.GetGenericArguments()[0];

        Object currentObject = GetCurrentObject(key, globalId, objectType);

        EditorGUI.BeginProperty(position, label, property);

        if (!string.IsNullOrEmpty(key.stringValue) &&
        currentObject == null)
        {
            var helpRect = position;
            helpRect.y += EditorGUIUtility.singleLineHeight + 2;
            helpRect.height = EditorGUIUtility.singleLineHeight * 2;

            EditorGUI.HelpBox(
                helpRect,
                "The referenced scene may not be loaded. Open the Bootstrap scene to load all scenes from the MultiSceneAsset.",
                MessageType.Error
            );

            const float buttonWidth = 42f;
            const float buttonHeight = 18f;
            const float padding = 5f;

            var buttonRect = new Rect(
                helpRect.xMax - buttonWidth - padding,
                helpRect.yMax - buttonHeight - padding,
                buttonWidth,
                buttonHeight
            );

            if (GUI.Button(buttonRect, "Fix"))
            {
                OpenBootstrapScene();
            }
        }

        EditorGUI.BeginChangeCheck();

        var fieldRect = position;
        fieldRect.height = EditorGUIUtility.singleLineHeight;

        var selected = EditorGUI.ObjectField(
            fieldRect,
            label,
            currentObject,
            objectType,
            true);

        if (EditorGUI.EndChangeCheck())
        {
            if (selected == null)
            {
                key.stringValue = string.Empty;
                globalId.stringValue = string.Empty;
            }
            else if (selected is Component component)
            {
                Assign(component.gameObject, component);
            }
            else if (selected is GameObject gameObject)
            {
                Assign(gameObject, gameObject);
            }
            else
            {
                Debug.LogWarning(
                    "CrossSceneReference only supports scene objects");
            }

            property.serializedObject.ApplyModifiedProperties();
        }

        void Assign(GameObject go, Object selectedObject)
        {
            var identity = go.GetComponent<CrossSceneIdentity>();

            if (identity == null)
            {
                identity = Undo.AddComponent<CrossSceneIdentity>(go);
            }

            if (string.IsNullOrEmpty(identity.Key))
            {
                Debug.LogError("Could not generate CrossSceneIdentity key");
                return;
            }

            key.stringValue = identity.Key;

            var globalObjectId =
                GlobalObjectId.GetGlobalObjectIdSlow(selectedObject);

            globalId.stringValue = globalObjectId.ToString();

            EditorUtility.SetDirty(identity);

            CrossSceneRegistry.MarkDirty();
        }

        EditorGUI.EndProperty();
    }

    private static void OpenBootstrapScene()
    {
        var loader = Object.FindAnyObjectByType<MultiSceneLoader>();

        string bootstrapPath = null;

        if (loader != null)
        {
            bootstrapPath = loader.gameObject.scene.path;
        }

        // Look in build settings
        if (string.IsNullOrEmpty(bootstrapPath))
        {
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled)
                    continue;

                var sceneAsset =
                    AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);

                if (sceneAsset == null)
                    continue;

                // Check for loader
                var sceneData = EditorSceneManager
                    .OpenScene(scene.path, OpenSceneMode.Additive);

                bool found = false;

                foreach (var root in sceneData.GetRootGameObjects())
                {
                    if (root.GetComponentInChildren<MultiSceneLoader>(true) != null)
                    {
                        found = true;
                        break;
                    }
                }

                EditorSceneManager.CloseScene(
                    sceneData,
                    true
                );

                if (found)
                {
                    bootstrapPath = scene.path;
                    break;
                }
            }
        }

        if (string.IsNullOrEmpty(bootstrapPath))
        {
            Debug.LogError("Could not find Bootstrap scene");
            return;
        }

        EditorSceneManager.OpenScene(
            bootstrapPath,
            OpenSceneMode.Single
        );
    }
}