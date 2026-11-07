
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(MultiSceneAsset))]
public sealed class MultiSceneAssetEditor : Editor
{
    private ReorderableList sceneList;

    private SerializedProperty scenesProperty;

    private void OnEnable()
    {
        scenesProperty = serializedObject.FindProperty("scenes");

        sceneList = new ReorderableList(
            serializedObject,
            scenesProperty,
            true,
            true,
            true,
            true
        )
        {
            drawHeaderCallback = rect =>
            {
                EditorGUI.LabelField(rect, "Scenes");
            },

            elementHeight =
                EditorGUIUtility.singleLineHeight + 8,

            drawElementCallback = (rect, index, active, focused) =>
                {
                    var element = scenesProperty.GetArrayElementAtIndex(index);

                    var sceneAsset = element.FindPropertyRelative("sceneAsset");
                    var sceneGuid = element.FindPropertyRelative("sceneGuid");
                    var sceneReference = element.FindPropertyRelative("sceneReference");

                    rect.y += 4;
                    rect.height = EditorGUIUtility.singleLineHeight;

                    EditorGUI.BeginProperty(rect, GUIContent.none, element);

                    EditorGUI.BeginChangeCheck();

                    var selectedScene = (SceneAsset)EditorGUI.ObjectField(
                        rect,
                        sceneAsset.objectReferenceValue,
                        typeof(SceneAsset),
                        false
                    );

                    if (EditorGUI.EndChangeCheck())
                    {
                        serializedObject.ApplyModifiedProperties();

                        var asset = (MultiSceneAsset)target;

                        Undo.RecordObject(asset, "Change Multi Scene");

                        asset.SetScene(index, selectedScene);

                        EditorUtility.SetDirty(asset);

                        serializedObject.Update();
                    }

                    EditorGUI.EndProperty();
                },

            onAddCallback = list =>
                {
                    var index = scenesProperty.arraySize;

                    scenesProperty.InsertArrayElementAtIndex(index);

                    var element = scenesProperty.GetArrayElementAtIndex(index);

                    element.FindPropertyRelative("sceneGuid").stringValue = "";
                    element.FindPropertyRelative("sceneAsset").objectReferenceValue = null;
                    element.FindPropertyRelative("scenePath").stringValue = "";
                },

            onRemoveCallback = list =>
                {
                    ReorderableList.defaultBehaviours.DoRemoveButton(list);
                }
        };
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.HelpBox(
            "Note: All scenes added must be configured as Addressable!",
            MessageType.Info
        );

        sceneList.DoLayoutList();

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
            MultiSceneEditorAutomation.Refresh();
        }
    }
}
