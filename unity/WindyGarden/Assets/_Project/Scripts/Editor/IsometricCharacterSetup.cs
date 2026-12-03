using System.IO;
using UnityEditor;
using UnityEngine;
using WindyGarden.Player;

namespace WindyGarden.EditorTools
{
    public static class IsometricCharacterSetup
    {
        private const string SheetPath = "Assets/_Project/Art/Characters/DandelionWalk-v1.png";
        private const string IdleSheetPath = "Assets/_Project/Art/Characters/DandelionIdle-v1.png";
        private const string FrontSheetPath = "Assets/_Project/Art/Characters/DandelionFrontIdle-v1.png";
        private const string PreviewPath = "Assets/_Project/Art/Characters/DandelionCharacter-v1.png";

        [MenuItem("Tools/Windy Garden/Apply Dandelion Character")]
        private static void ApplyDandelion() => Apply();

        [MenuItem("Tools/Windy Garden/Apply Directional Walk And Front Idle")]
        private static void ApplyFrontIdle() => Apply();

        [MenuItem("Tools/Windy Garden/Apply Idle Breathing And Breeze")]
        private static void ApplyIdle() => Apply();

        [MenuItem("Tools/Windy Garden/Apply Isometric Walk Character")]
        private static void Apply()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before applying the character.");
                return;
            }
            PlayerController player = Selection.activeGameObject != null
                ? Selection.activeGameObject.GetComponent<PlayerController>() : null;
            if (player == null) player = Object.FindAnyObjectByType<PlayerController>();
            Camera camera = Camera.main;
            if (player == null || camera == null)
            {
                Debug.LogError("Open Garden with a Player Controller and a Main Camera.");
                return;
            }

            MeasureSheet(SheetPath, false, out Vector2[] pivots, out float maxHeight);
            MeasureSheet(IdleSheetPath, true, out Vector2[] idlePivots, out float idleMaxHeight);
            MeasureSheet(FrontSheetPath, true, out Vector2[] frontPivots, out float frontMaxHeight, 2, 2);
            Texture2D sheet = ImportSheet(SheetPath);
            Texture2D idleSheet = ImportSheet(IdleSheetPath);
            Texture2D frontSheet = ImportSheet(FrontSheetPath);
            if (sheet == null || idleSheet == null || frontSheet == null) return;

            ApplyToPlayer(player, camera, sheet, pivots, maxHeight, idleSheet, idlePivots, idleMaxHeight,
                frontSheet, frontPivots, frontMaxHeight);
        }

        private static void MeasureSheet(string path, bool anchorToFeet, out Vector2[] pivots, out float maxHeight,
            int columns = 4, int rows = 4)
        {
            // Locate feet without changing the PNG or cancelling upper-body breathing.
            pivots = new Vector2[columns * rows];
            maxHeight = 0f;
            Texture2D image = new Texture2D(2, 2);
            try
            {
                if (!ImageConversion.LoadImage(image, File.ReadAllBytes(path)))
                    throw new System.InvalidOperationException("Cannot read character sheet.");
                Color32[] pixels = image.GetPixels32();
                for (int i = 0; i < pivots.Length; i++)
                {
                    Rect rect = IsometricWalkAnimator.FrameRect(image.width, image.height, i, columns, rows);
                    int minX = (int)rect.width, minY = (int)rect.height, maxX = -1, maxY = -1;
                    for (int y = 0; y < (int)rect.height; y++)
                    for (int x = 0; x < (int)rect.width; x++)
                    {
                        if (pixels[((int)rect.y + y) * image.width + (int)rect.x + x].a < 128) continue;
                        minX = Mathf.Min(minX, x);
                        minY = Mathf.Min(minY, y);
                        maxX = Mathf.Max(maxX, x);
                        maxY = Mathf.Max(maxY, y);
                    }
                    if (maxY < minY) throw new System.InvalidOperationException("Empty animation frame: " + i);
                    if (anchorToFeet)
                    {
                        int footMinX = (int)rect.width, footMaxX = -1;
                        int footTop = minY + Mathf.Max(1, Mathf.RoundToInt((maxY - minY + 1) * 0.15f));
                        for (int y = minY; y <= Mathf.Min(footTop, (int)rect.height - 1); y++)
                        for (int x = minX; x <= maxX; x++)
                        {
                            if (pixels[((int)rect.y + y) * image.width + (int)rect.x + x].a < 128) continue;
                            footMinX = Mathf.Min(footMinX, x);
                            footMaxX = Mathf.Max(footMaxX, x);
                        }
                        if (footMaxX >= footMinX)
                        {
                            minX = footMinX;
                            maxX = footMaxX;
                        }
                    }
                    pivots[i] = new Vector2((minX + maxX + 1) * 0.5f / rect.width, minY / rect.height);
                    maxHeight = Mathf.Max(maxHeight, maxY - minY + 1);
                }
            }
            finally { Object.DestroyImmediate(image); }
        }

        private static Texture2D ImportSheet(string path)
        {
            AssetDatabase.ImportAsset(path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            SpriteRenderingQuality.ConfigureDetailedTexture(importer);
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void ApplyToPlayer(PlayerController player, Camera camera, Texture2D sheet,
            Vector2[] pivots, float maxHeight, Texture2D idleSheet, Vector2[] idlePivots, float idleMaxHeight,
            Texture2D frontSheet, Vector2[] frontPivots, float frontMaxHeight)
        {
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply isometric walk character");
            Transform visual = player.transform.Find("CharacterVisual");
            if (visual == null)
            {
                GameObject created = new GameObject("CharacterVisual");
                Undo.RegisterCreatedObjectUndo(created, "Create character visual");
                Undo.SetTransformParent(created.transform, player.transform, "Parent character visual");
                visual = created.transform;
            }
            Undo.RecordObject(visual, "Position character");
            CharacterController controller = player.GetComponent<CharacterController>();
            visual.localPosition = controller != null
                ? controller.center - Vector3.up * controller.height * 0.5f : Vector3.down;
            visual.localScale = Vector3.one;
            SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = Undo.AddComponent<SpriteRenderer>(visual.gameObject);
            if (visual.GetComponent<CharacterBillboard>() == null)
                Undo.AddComponent<CharacterBillboard>(visual.gameObject);
            IsometricWalkAnimator animator = visual.GetComponent<IsometricWalkAnimator>();
            if (animator == null) animator = Undo.AddComponent<IsometricWalkAnimator>(visual.gameObject);
            Undo.RecordObject(animator, "Configure walk animation");
            animator.Configure(sheet, player.transform, pivots, maxHeight / 2f);
            animator.ConfigureIdle(idleSheet, idlePivots, idleMaxHeight / 2f);
            animator.ConfigureFrontIdle(frontSheet, frontPivots, frontMaxHeight / 2f);
            animator.enabled = true;

            MeasureSheet(PreviewPath, true, out Vector2[] previewPivots, out float previewHeight, 1, 1);
            AssetDatabase.ImportAsset(PreviewPath);
            TextureImporter previewImporter = AssetImporter.GetAtPath(PreviewPath) as TextureImporter;
            if (previewImporter != null)
            {
                previewImporter.textureType = TextureImporterType.Sprite;
                previewImporter.spriteImportMode = SpriteImportMode.Single;
                previewImporter.spritePixelsPerUnit = previewHeight / 2f;
                previewImporter.alphaIsTransparency = true;
                previewImporter.mipmapEnabled = false;
                SpriteRenderingQuality.ConfigureDetailedTexture(previewImporter);
                previewImporter.npotScale = TextureImporterNPOTScale.None;
                previewImporter.textureCompression = TextureImporterCompression.Uncompressed;
                previewImporter.maxTextureSize = 2048;
                TextureImporterSettings previewSettings = new TextureImporterSettings();
                previewImporter.ReadTextureSettings(previewSettings);
                previewSettings.spriteAlignment = (int)SpriteAlignment.Custom;
                previewSettings.spritePivot = previewPivots[0];
                previewImporter.SetTextureSettings(previewSettings);
                previewImporter.SaveAndReimport();
                Undo.RecordObject(renderer, "Assign dandelion character preview");
                renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PreviewPath);
            }

            MeshRenderer capsule = player.GetComponent<MeshRenderer>();
            if (capsule != null)
            {
                Undo.RecordObject(capsule, "Hide capsule");
                capsule.enabled = false;
            }
            // Character updates must preserve the calibrated background projection and room framing.
            visual.rotation = camera.transform.rotation;
            Undo.CollapseUndoOperations(group);
            Selection.activeGameObject = visual.gameObject;
            Debug.Log("Directional walk and front idle ready. Save (Ctrl+S), enter Play mode, then release movement for 5 seconds to face front.", visual);
        }
    }
}
