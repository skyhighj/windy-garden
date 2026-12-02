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
    public static class MusicRoomSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Garden.unity";
        private const string MaterialFolder = "Assets/_Project/Art/Materials/MusicRoom";
        private const string RootName = "MusicRoom";
        private const float Width = 10f;
        private const float Depth = 8f;
        private const float WallHeight = 3.2f;
        private const float WallThickness = 0.25f;

        [MenuItem("Tools/Windy Garden/Build Music Room")]
        public static void BuildCurrentScene()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before building the room.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            GameObject existing = FindRoot(scene, RootName);
            if (existing != null)
            {
                Selection.activeGameObject = existing;
                Debug.Log("MusicRoom already exists; keeping your room edits.", existing);
                return;
            }
            PlayerController player = FindInScene<PlayerController>(scene);
            Camera camera = FindInScene<Camera>(scene);
            if (player == null || camera == null)
                throw new InvalidOperationException("Open Garden with Player Controller and Main Camera first.");
            if (Shader.Find("Universal Render Pipeline/Lit") == null)
                throw new InvalidOperationException("The URP Lit shader is required.");

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Build music room");
            Material floorMaterial = GetMaterial("Floor", new Color(0.53f, 0.35f, 0.22f));
            Material plankA = GetMaterial("PlankA", new Color(0.70f, 0.51f, 0.32f));
            Material plankB = GetMaterial("PlankB", new Color(0.66f, 0.46f, 0.29f));
            Material wallMaterial = GetMaterial("WallCream", new Color(0.88f, 0.83f, 0.69f));
            Material panelMaterial = GetMaterial("WallSage", new Color(0.43f, 0.55f, 0.43f));
            Material trimMaterial = GetMaterial("WoodTrim", new Color(0.36f, 0.25f, 0.17f));

            // Preserve the original test objects and their references for Undo.
            DisableTestRoot(scene, "Ground");
            DisableTestRoot(scene, "Wall");
            GameObject root = CreateObject(RootName, null);
            SceneManager.MoveGameObjectToScene(root, scene);
            Transform architecture = CreateObject("Architecture", root.transform).transform;
            Transform details = CreateObject("Details", root.transform).transform;
            Transform boundaries = CreateObject("InvisibleBoundaries", root.transform).transform;

            GameObject floor = Box("RoomGround", architecture, new Vector3(0f, -0.1f, 0f),
                new Vector3(Width, 0.2f, Depth), floorMaterial, true);
            for (int i = 0; i < 10; i++)
                Box("FloorPlank_" + i, details, new Vector3(-4.5f + i, -0.003f, 0f),
                    new Vector3(0.98f, 0.012f, Depth - 0.02f), i % 2 == 0 ? plankA : plankB, false);

            Box("BackWall", architecture, new Vector3(0f, WallHeight * 0.5f, Depth * 0.5f + WallThickness * 0.5f),
                new Vector3(Width + WallThickness * 2f, WallHeight, WallThickness), wallMaterial, true);
            Box("LeftWall", architecture, new Vector3(-Width * 0.5f - WallThickness * 0.5f, WallHeight * 0.5f, 0f),
                new Vector3(WallThickness, WallHeight, Depth + WallThickness * 2f), wallMaterial, true);
            Box("BackPanel", details, new Vector3(0f, 0.55f, 3.995f),
                new Vector3(Width, 1.1f, 0.02f), panelMaterial, false);
            Box("LeftPanel", details, new Vector3(-4.995f, 0.55f, 0f),
                new Vector3(0.02f, 1.1f, Depth), panelMaterial, false);
            Box("BackSkirting", details, new Vector3(0f, 0.08f, 3.97f),
                new Vector3(Width, 0.16f, 0.07f), trimMaterial, false);
            Box("LeftSkirting", details, new Vector3(-4.97f, 0.08f, 0f),
                new Vector3(0.07f, 0.16f, Depth), trimMaterial, false);
            Box("BackTopTrim", details, new Vector3(0f, WallHeight, 4.125f),
                new Vector3(10.5f, 0.12f, 0.3f), trimMaterial, false);
            Box("LeftTopTrim", details, new Vector3(-5.125f, WallHeight, 0f),
                new Vector3(0.3f, 0.12f, 8.5f), trimMaterial, false);
            Boundary("FrontBoundary", boundaries, new Vector3(0f, WallHeight * 0.5f, -4.15f),
                new Vector3(10.6f, WallHeight, 0.3f));
            Boundary("RightBoundary", boundaries, new Vector3(5.15f, WallHeight * 0.5f, 0f),
                new Vector3(0.3f, WallHeight, 8.6f));

            CharacterController controller = player.GetComponent<CharacterController>();
            bool controllerEnabled = controller != null && controller.enabled;
            if (controller != null) controller.enabled = false;
            Undo.RecordObject(player.transform, "Place player inside room");
            player.transform.position = new Vector3(0f, controller != null
                ? controller.height * 0.5f - controller.center.y + 0.02f : 1.02f, 0f);
            if (controller != null) controller.enabled = controllerEnabled;

            FurniturePlacement placement = FindInScene<FurniturePlacement>(scene);
            if (placement == null)
            {
                GameObject system = CreateObject("FurnitureSystem", null);
                SceneManager.MoveGameObjectToScene(system, scene);
                placement = Undo.AddComponent<FurniturePlacement>(system);
            }
            Undo.RecordObject(placement, "Connect room placement floor");
            SerializedObject serializedPlacement = new SerializedObject(placement);
            serializedPlacement.FindProperty("ground").objectReferenceValue = floor.GetComponent<Collider>();
            serializedPlacement.FindProperty("player").objectReferenceValue = player;
            serializedPlacement.FindProperty("placementCamera").objectReferenceValue = camera;
            serializedPlacement.FindProperty("gridSize").floatValue = 1f;
            serializedPlacement.ApplyModifiedProperties();

            Transform focus = CreateObject("RoomCameraFocus", root.transform).transform;
            focus.position = new Vector3(0f, 1.2f, 0f);
            Vector3 offset = new Vector3(10f, 10f, -10f);
            Undo.RecordObject(camera, "Frame the room");
            camera.orthographic = true;
            camera.orthographicSize = Mathf.Max(6.2f, 7.3f / Mathf.Max(0.6f, camera.aspect));
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.15f, 0.19f, 0.18f);
            Undo.RecordObject(camera.transform, "Position room camera");
            camera.transform.SetPositionAndRotation(focus.position + offset, Quaternion.LookRotation(-offset));
            CameraFollow follow = camera.GetComponent<CameraFollow>();
            if (follow == null) follow = Undo.AddComponent<CameraFollow>(camera.gameObject);
            Undo.RecordObject(follow, "Follow room focus");
            SerializedObject serializedFollow = new SerializedObject(follow);
            serializedFollow.FindProperty("target").objectReferenceValue = focus;
            serializedFollow.FindProperty("offset").vector3Value = offset;
            serializedFollow.ApplyModifiedProperties();

            Physics.SyncTransforms();
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = root;
            ValidateRoom();
            Debug.Log("Music room built: 10 x 8, two visible walls, two invisible boundaries, 1-unit placement grid. Save the scene.", root);
        }

        [MenuItem("Tools/Windy Garden/Validate Music Room")]
        public static void ValidateRoom()
        {
            Scene scene = SceneManager.GetActiveScene();
            GameObject root = FindRoot(scene, RootName);
            if (root == null) throw new InvalidOperationException("MusicRoom is missing.");
            Collider floor = root.transform.Find("Architecture/RoomGround").GetComponent<Collider>();
            Physics.SyncTransforms();
            Require(floor.Raycast(new Ray(new Vector3(0f, 5f, 0f), Vector3.down), out RaycastHit hit, 10f)
                && Mathf.Abs(hit.point.y) < 0.001f, "Floor top must be at y=0.");
            Require(!floor.Raycast(new Ray(new Vector3(5.5f, 5f, 0f), Vector3.down), out _, 10f), "Floor must end at room edge.");
            string[] names = { "Architecture/LeftWall", "Architecture/BackWall",
                "InvisibleBoundaries/RightBoundary", "InvisibleBoundaries/FrontBoundary" };
            Vector3[] directions = { Vector3.left, Vector3.forward, Vector3.right, Vector3.back };
            Vector3 origin = new Vector3(0f, 1f, 0f);
            for (int i = 0; i < names.Length; i++)
            {
                Collider wall = root.transform.Find(names[i]).GetComponent<Collider>();
                Require(wall.enabled && !wall.isTrigger && wall.Raycast(new Ray(origin, directions[i]), out _, 6f),
                    "Boundary is missing or passable: " + names[i]);
            }
            FurniturePlacement placement = FindInScene<FurniturePlacement>(scene);
            Require(placement != null && new SerializedObject(placement).FindProperty("ground").objectReferenceValue == floor,
                "Furniture placement must reference RoomGround.");
            PlayerController player = FindInScene<PlayerController>(scene);
            Require(player != null && Mathf.Abs(player.transform.position.x) < 4.5f
                && Mathf.Abs(player.transform.position.z) < 3.5f, "Player must start inside the room.");
            ValidateControllerMovement(player);
            Debug.Log("MUSIC_ROOM_VALIDATION_PASSED: floor height, floor edge, four solid boundaries, placement reference, player spawn and controller collision sweeps.");
        }

        private static void ValidateControllerMovement(PlayerController player)
        {
            CharacterController actualController = player.GetComponent<CharacterController>();
            bool originalEnabled = actualController != null && actualController.enabled;
            GameObject probe = new GameObject("MusicRoomCollisionProbe") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                if (actualController != null) actualController.enabled = false;
                CharacterController controller = probe.AddComponent<CharacterController>();
                controller.height = 2f;
                controller.radius = 0.5f;
                controller.center = Vector3.zero;
                controller.stepOffset = 0.3f;
                Vector3[] movements = { Vector3.right * 20f, Vector3.left * 20f,
                    Vector3.forward * 20f, Vector3.back * 20f,
                    new Vector3(20f, 0f, 20f), new Vector3(-20f, 0f, 20f),
                    new Vector3(20f, 0f, -20f), new Vector3(-20f, 0f, -20f) };
                foreach (Vector3 movement in movements)
                {
                    controller.enabled = false;
                    probe.transform.position = new Vector3(0f, 1.05f, 0f);
                    controller.enabled = true;
                    Physics.SyncTransforms();
                    CollisionFlags result = controller.Move(movement);
                    Vector3 position = probe.transform.position;
                    Require((result & CollisionFlags.Sides) != 0, "Controller must collide with room boundaries.");
                    Require(Mathf.Abs(position.x) <= 4.65f && Mathf.Abs(position.z) <= 3.65f,
                        "Controller escaped room bounds: " + position);
                    if (Mathf.Abs(movement.x) > 0.1f)
                        Require(Mathf.Abs(position.x) >= 4.3f, "Controller stopped before the X boundary.");
                    if (Mathf.Abs(movement.z) > 0.1f)
                        Require(Mathf.Abs(position.z) >= 3.3f, "Controller stopped before the Z boundary.");
                }
                controller.enabled = false;
                probe.transform.position = new Vector3(0f, 3f, 0f);
                controller.enabled = true;
                Physics.SyncTransforms();
                CollisionFlags floorResult = controller.Move(Vector3.down * 10f);
                Require((floorResult & CollisionFlags.Below) != 0
                    && probe.transform.position.y > 0.9f && probe.transform.position.y < 1.2f,
                    "Controller must land on the room floor.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(probe);
                if (actualController != null) actualController.enabled = originalEnabled;
                Physics.SyncTransforms();
            }
        }

        // Batch entry point: the Editor must be closed before invoking this.
        public static void BuildForBatch()
        {
            EditorSceneManager.OpenScene(ScenePath);
            BuildCurrentScene();
            ValidateRoom();
            if (!EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath))
                throw new InvalidOperationException("Could not save Garden scene.");
            AssetDatabase.SaveAssets();
            Debug.Log("MUSIC_ROOM_SCENE_SAVED");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T result = root.GetComponentInChildren<T>();
                if (result != null) return result;
            }
            return null;
        }

        private static GameObject FindRoot(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == name) return root;
            return null;
        }

        private static void DisableTestRoot(Scene scene, string name)
        {
            GameObject item = FindRoot(scene, name);
            if (item == null) return;
            Undo.RecordObject(item, "Disable test geometry");
            item.SetActive(false);
        }

        private static GameObject CreateObject(string name, Transform parent)
        {
            GameObject item = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(item, "Create room object");
            if (parent != null) Undo.SetTransformParent(item.transform, parent, "Parent room object");
            return item;
        }

        private static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material, bool solid)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            Undo.RegisterCreatedObjectUndo(item, "Create room box");
            Undo.SetTransformParent(item.transform, parent, "Parent room box");
            item.transform.localPosition = position;
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) Undo.DestroyObjectImmediate(item.GetComponent<Collider>());
            return item;
        }

        private static void Boundary(string name, Transform parent, Vector3 position, Vector3 size)
        {
            GameObject item = CreateObject(name, parent);
            item.transform.localPosition = position;
            BoxCollider collider = Undo.AddComponent<BoxCollider>(item);
            collider.size = size;
        }

        private static Material GetMaterial(string name, Color color)
        {
            EnsureFolder(MaterialFolder);
            string path = MaterialFolder + "/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            material.SetFloat("_Smoothness", 0f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int split = path.LastIndexOf('/');
            string parent = path.Substring(0, split);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(split + 1));
        }
    }
}
