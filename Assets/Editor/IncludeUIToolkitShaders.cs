using UnityEditor;
using UnityEngine;

public static class IncludeUIToolkitShaders
{
    [MenuItem("Tools/Include UI Toolkit Shaders")]
    static void Include()
    {
        var graphicsSettings = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath(
                "ProjectSettings/GraphicsSettings.asset"
            )[0]
        );

        var shaders = new[]
        {
            Shader.Find("Hidden/Internal-UIRDefault"),
            Shader.Find("Hidden/Internal-UIRAtlasBlitCopy"),
            Shader.Find("UI/Default"),
            Shader.Find("UI/DefaultETC1"),
            Shader.Find("Hidden/UIR/GaussianBlur"),
            Shader.Find("Hidden/UIR/ColorEffect"),
            Shader.Find("Hidden/UIR/DropShadowComposite"),
            Shader.Find("Hidden/Internal-UIE-ColorConversionBlit"),
        };

        var property = graphicsSettings.FindProperty(
            "m_AlwaysIncludedShaders"
        );

        foreach (var shader in shaders)
        {
            if (shader == null)
            {
                Debug.LogError("Could not find UI Toolkit shader!");
                continue;
            }

            bool exists = false;

            for (int i = 0; i < property.arraySize; i++)
            {
                if (property.GetArrayElementAtIndex(i)
                    .objectReferenceValue == shader)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                int index = property.arraySize;
                property.InsertArrayElementAtIndex(index);
                property.GetArrayElementAtIndex(index)
                    .objectReferenceValue = shader;
            }

            Debug.Log("Included: " + shader.name);
        }

        graphicsSettings.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }
}