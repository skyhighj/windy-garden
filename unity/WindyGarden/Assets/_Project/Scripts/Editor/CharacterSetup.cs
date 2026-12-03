using System.IO;
using UnityEditor;
using UnityEngine;
using WindyGarden.Player;

namespace WindyGarden.EditorTools
{
    public static class CharacterSetup
    {
        private const string ImagePath = "Assets/_Project/Art/Characters/GardenCharacter.png";
        private const string VisualName = "CharacterVisual";

        [MenuItem("Tools/Windy Garden/Apply Character Image")]
        private static void ApplyCharacterImage()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before applying the character image.");
                return;
            }

            PlayerController player = Selection.activeGameObject != null
                ? Selection.activeGameObject.GetComponent<PlayerController>() : null;
            if (player == null) player = Object.FindAnyObjectByType<PlayerController>();
            if (player == null)
            {
                Debug.LogError("Open Garden and select the Player with Player Controller attached.");
                return;
            }

            AssetDatabase.ImportAsset(ImagePath);
            TextureImporter importer = AssetImporter.GetAtPath(ImagePath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("Character image was not found: " + ImagePath);
                return;
            }

            // Locate the visible feet so transparent margins do not cause hovering.
            Texture2D image = new Texture2D(2, 2);
            int minX, minY, maxX, maxY;
            int width, height;
            try
            {
                if (!ImageConversion.LoadImage(image, File.ReadAllBytes(ImagePath)))
                    throw new System.InvalidOperationException("Cannot read character PNG.");
                width = image.width;
                height = image.height;
                minX = width;
                minY = height;
                maxX = maxY = -1;
                Color32[] pixels = image.GetPixels32();
                for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    if (pixels[y * width + x].a < 32) continue;
                    minX = Mathf.Min(minX, x);
                    maxX = Mathf.Max(maxX, x);
                    minY = Mathf.Min(minY, y);
                    maxY = Mathf.Max(maxY, y);
                }
            }
            finally
            {
                Object.DestroyImmediate(image);
            }
            if (maxY < minY) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = (maxY - minY + 1) / 2f;
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2((minX + maxX + 1) * 0.5f / width, minY / (float)height);
            importer.SetTextureSettings(settings);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            SpriteRenderingQuality.ConfigureDetailedTexture(importer);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ImagePath);
            if (sprite == null) return;

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply character image");
            Transform visual = player.transform.Find(VisualName);
            if (visual == null)
            {
                GameObject created = new GameObject(VisualName);
                Undo.RegisterCreatedObjectUndo(created, "Create character visual");
                Undo.SetTransformParent(created.transform, player.transform, "Parent character visual");
                visual = created.transform;
            }
            Undo.RecordObject(visual, "Position character visual");
            CharacterController controller = player.GetComponent<CharacterController>();
            visual.localPosition = controller != null
                ? controller.center - Vector3.up * (controller.height * 0.5f)
                : Vector3.down;
            visual.localScale = Vector3.one;
            visual.rotation = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity;

            SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = Undo.AddComponent<SpriteRenderer>(visual.gameObject);
            Undo.RecordObject(renderer, "Assign character sprite");
            renderer.sprite = sprite;
            IsometricWalkAnimator walkAnimator = visual.GetComponent<IsometricWalkAnimator>();
            if (walkAnimator != null)
            {
                Undo.RecordObject(walkAnimator, "Disable walk sheet");
                walkAnimator.enabled = false;
            }
            if (visual.GetComponent<CharacterBillboard>() == null)
                Undo.AddComponent<CharacterBillboard>(visual.gameObject);

            MeshRenderer capsule = player.GetComponent<MeshRenderer>();
            if (capsule != null)
            {
                Undo.RecordObject(capsule, "Hide capsule mesh");
                capsule.enabled = false;
            }
            Undo.CollapseUndoOperations(undoGroup);
            Selection.activeGameObject = visual.gameObject;
            Debug.Log("Character image applied. Save the scene (Ctrl+S), then enter Play mode.", visual);
        }
    }
}
