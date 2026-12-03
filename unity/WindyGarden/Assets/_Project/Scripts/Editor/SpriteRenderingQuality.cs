using UnityEditor;
using UnityEngine;

namespace WindyGarden.EditorTools
{
    // These assets contain fine, high-resolution pixel illustration, rather than
    // low-resolution sprites intended only for exact integer enlargement.
    public static class SpriteRenderingQuality
    {
        public static void ConfigureDetailedTexture(TextureImporter importer)
        {
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }

        [MenuItem("Tools/Windy Garden/Rendering/Use High Clarity (2x)")]
        private static void HighClarity() => ApplyRenderScale(2f);

        [MenuItem("Tools/Windy Garden/Rendering/Use Native Resolution (Lower GPU Cost)")]
        private static void NativeResolution() => ApplyRenderScale(1f);

        private static void ApplyRenderScale(float scale)
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before changing saved rendering quality.");
                return;
            }
            UnityEngine.Object pipeline = AssetDatabase.LoadMainAssetAtPath("Assets/Settings/PC_RPAsset.asset");
            if (pipeline == null) return;
            Undo.RecordObject(pipeline, "Change sprite rendering quality");
            SerializedObject settings = new SerializedObject(pipeline);
            settings.FindProperty("m_RenderScale").floatValue = scale;
            settings.FindProperty("m_UseAdaptivePerformance").boolValue = false;
            settings.ApplyModifiedProperties();
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            Debug.Log("Desktop render scale is now " + scale + ". High Clarity uses more GPU memory and fill rate.");
        }
    }
}
