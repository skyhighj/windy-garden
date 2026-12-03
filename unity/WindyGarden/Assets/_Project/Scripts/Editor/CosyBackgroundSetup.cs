using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WindyGarden.Placement;
using WindyGarden.Player;
using WindyGarden.View;

namespace WindyGarden.EditorTools
{
    public static class CosyBackgroundSetup
    {
        private const string SourceScene = "Assets/_Project/Scenes/Garden.unity";
        private const string DestinationScene = "Assets/_Project/Scenes/CosyMusicRoom.unity";
        private const string ImagePath = "Assets/_Project/Art/Environment/CosyMusicRoom-v1.png";
        private const string RootName = "CosyBackground";
        private const float RoomSize = 10f;
        // Measured floor diamond in the generated v1 art, in normalized image coordinates.
        private const float FloorWidthFraction = 0.786f;
        private const float FloorHeightFraction = 0.620f;
        private const float FloorCenterY = 0.307f; // Measured from image bottom.

        [MenuItem("Tools/Windy Garden/Open Cosy Background Room")]
        public static void BuildOrOpen()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before opening the background room.");
                return;
            }
            Scene active = SceneManager.GetActiveScene();
            if (active.path != SourceScene && active.path != DestinationScene)
                throw new InvalidOperationException("Open Garden or CosyMusicRoom first.");
            if (active.isDirty && !EditorSceneManager.SaveScene(active))
                throw new InvalidOperationException("Could not save the current scene.");

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(DestinationScene) == null)
            {
                if (!AssetDatabase.CopyAsset(SourceScene, DestinationScene))
                    throw new InvalidOperationException("Could not copy Garden to CosyMusicRoom.");
            }
            Scene scene = EditorSceneManager.OpenScene(DestinationScene);
            foreach (GameObject item in scene.GetRootGameObjects())
            {
                if (item.name != RootName) continue;
                Selection.activeGameObject = item;
                Debug.Log("Opened the existing cosy background room; keeping scene edits.", item);
                return;
            }
            Build(scene);
            Validate();
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save cosy room.");
            AssetDatabase.SaveAssets();
            Debug.Log("COSY_BACKGROUND_SAVED: original Garden preserved; open floor is walkable, rear scenery is fixed.");
        }

        private static void Build(Scene scene)
        {
            PlayerController player = FindInScene<PlayerController>(scene);
            Camera camera = FindInScene<Camera>(scene);
            if (player == null || camera == null)
                throw new InvalidOperationException("Player and Main Camera are required.");
            AssetDatabase.ImportAsset(ImagePath);
            TextureImporter importer = AssetImporter.GetAtPath(ImagePath) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Background PNG is missing.");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            SpriteRenderingQuality.ConfigureDetailedTexture(importer);
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            Sprite background = AssetDatabase.LoadAssetAtPath<Sprite>(ImagePath);
            if (background == null) throw new InvalidOperationException("Background sprite import failed.");

            foreach (GameObject item in scene.GetRootGameObjects())
                if (item.name == "MusicRoom" || item.name == "Ground" || item.name == "Wall") item.SetActive(false);
            FurniturePlacement placement = FindInScene<FurniturePlacement>(scene);
            if (placement != null) placement.enabled = false;

            GameObject root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            GameObject collisionRoot = Child("WalkableFloorAndBounds", root.transform);
            Solid("Floor", collisionRoot.transform, new Vector3(0f, -0.1f, 0f), new Vector3(RoomSize, 0.2f, RoomSize));
            Solid("FrontEdge", collisionRoot.transform, new Vector3(0f, 2f, -5.15f), new Vector3(10.6f, 4f, 0.3f));
            Solid("RightEdge", collisionRoot.transform, new Vector3(5.15f, 2f, 0f), new Vector3(0.3f, 4f, 10.6f));
            // Block the drawn stair, shelves, window-seat and plant regions along the rear walls.
            Solid("LeftScenery", collisionRoot.transform, new Vector3(-4f, 2f, 0f), new Vector3(2f, 4f, 10.6f));
            Solid("RearScenery", collisionRoot.transform, new Vector3(0f, 2f, 4f), new Vector3(10.6f, 4f, 2f));

            float imageWidth = background.texture.width;
            float imageHeight = background.texture.height;
            float pixelsPerWorldUnit = imageWidth * FloorWidthFraction / (Mathf.Sqrt(2f) * RoomSize);
            float slope = imageHeight * FloorHeightFraction / (imageWidth * FloorWidthFraction);
            float pitch = Mathf.Asin(Mathf.Clamp(slope, 0.1f, 0.9f));
            float focusHeight = (0.5f - FloorCenterY) * imageHeight / (pixelsPerWorldUnit * Mathf.Cos(pitch));
            Transform focus = Child("CameraFocus", root.transform).transform;
            focus.position = new Vector3(0f, focusHeight, 0f);
            Quaternion rotation = Quaternion.Euler(pitch * Mathf.Rad2Deg, -45f, 0f);
            Vector3 offset = rotation * Vector3.back * 20f;
            camera.transform.SetPositionAndRotation(focus.position + offset, rotation);
            camera.orthographic = true;
            float halfHeight = imageHeight / pixelsPerWorldUnit * 0.5f;
            float halfWidth = imageWidth / pixelsPerWorldUnit * 0.5f;
            camera.orthographicSize = Mathf.Max(halfHeight, halfWidth / Mathf.Max(0.5f, camera.aspect)) * 1.08f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.065f, 0.055f);
            camera.allowMSAA = false;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            CameraFollow follow = camera.GetComponent<CameraFollow>();
            if (follow == null) follow = camera.gameObject.AddComponent<CameraFollow>();
            SerializedObject followSettings = new SerializedObject(follow);
            followSettings.FindProperty("target").objectReferenceValue = focus;
            followSettings.FindProperty("offset").vector3Value = offset;
            followSettings.ApplyModifiedPropertiesWithoutUndo();

            GameObject backdrop = Child("FixedRoomArtwork", root.transform);
            backdrop.transform.SetPositionAndRotation(camera.transform.position + camera.transform.forward * 40f, rotation);
            backdrop.transform.localScale = Vector3.one * (background.pixelsPerUnit / pixelsPerWorldUnit);
            SpriteRenderer renderer = backdrop.AddComponent<SpriteRenderer>();
            renderer.sprite = background;
            renderer.sortingOrder = -100;
            SpriteRenderer characterRenderer = player.GetComponentInChildren<SpriteRenderer>();
            if (characterRenderer != null && characterRenderer.sharedMaterial != null)
                renderer.sharedMaterial = characterRenderer.sharedMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            CharacterController controller = player.GetComponent<CharacterController>();
            bool enabledBefore = controller != null && controller.enabled;
            if (controller != null) controller.enabled = false;
            player.transform.position = new Vector3(0f, controller != null
                ? controller.height * 0.5f - controller.center.y + 0.02f : 1.02f, 0f);
            if (controller != null) controller.enabled = enabledBefore;
            if (characterRenderer != null) characterRenderer.transform.rotation = rotation;
            Physics.SyncTransforms();
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = root;
        }

        [MenuItem("Tools/Windy Garden/Validate Cosy Background Room")]
        public static void Validate()
        {
            Scene scene = SceneManager.GetActiveScene();
            GameObject root = null;
            foreach (GameObject item in scene.GetRootGameObjects()) if (item.name == RootName) root = item;
            Require(root != null, "CosyBackground root is missing.");
            Collider floor = root.transform.Find("WalkableFloorAndBounds/Floor").GetComponent<Collider>();
            Physics.SyncTransforms();
            Require(floor.Raycast(new Ray(new Vector3(0f, 5f, 0f), Vector3.down), out RaycastHit hit, 10f)
                && Mathf.Abs(hit.point.y) < 0.001f, "Floor height is incorrect.");
            PlayerController player = FindInScene<PlayerController>(scene);
            CharacterController actual = player.GetComponent<CharacterController>();
            bool enabledBefore = actual != null && actual.enabled;
            GameObject probe = new GameObject("CosyRoomValidationProbe") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                if (actual != null) actual.enabled = false;
                CharacterController controller = probe.AddComponent<CharacterController>();
                controller.height = 2f;
                controller.radius = 0.5f;
                Vector3[] moves = { Vector3.right * 20f, Vector3.left * 20f, Vector3.forward * 20f, Vector3.back * 20f,
                    new Vector3(20f,0f,20f), new Vector3(-20f,0f,20f),
                    new Vector3(20f,0f,-20f), new Vector3(-20f,0f,-20f) };
                foreach (Vector3 move in moves)
                {
                    controller.enabled = false;
                    probe.transform.position = new Vector3(0f, 1.05f, 0f);
                    controller.enabled = true;
                    Physics.SyncTransforms();
                    CollisionFlags flags = controller.Move(move);
                    Vector3 p = probe.transform.position;
                    Require((flags & CollisionFlags.Sides) != 0 && p.x > -2.7f && p.x < 4.7f
                        && p.z > -4.7f && p.z < 2.7f, "Controller entered scenery or escaped the floor: " + p);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(probe);
                if (actual != null) actual.enabled = enabledBefore;
                Physics.SyncTransforms();
            }
            FurniturePlacement placement = FindInScene<FurniturePlacement>(scene);
            Require(placement == null || !placement.enabled, "Placement must be disabled for the fixed background scene.");
            Require(root.transform.Find("FixedRoomArtwork").GetComponent<SpriteRenderer>().sprite != null, "Artwork is missing.");
            Debug.Log("COSY_BACKGROUND_VALIDATION_PASSED: artwork, floor, eight collision sweeps and fixed-scenery mode.");
        }

        private static GameObject Child(string name, Transform parent)
        {
            GameObject result = new GameObject(name);
            result.transform.SetParent(parent, false);
            return result;
        }

        private static void Solid(string name, Transform parent, Vector3 position, Vector3 size)
        {
            GameObject item = Child(name, parent);
            item.transform.localPosition = position;
            item.AddComponent<BoxCollider>().size = size;
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T component = root.GetComponentInChildren<T>();
                if (component != null) return component;
            }
            return null;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
