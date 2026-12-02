using UnityEngine;
using UnityEngine.InputSystem;
using WindyGarden.Player;

namespace WindyGarden.Placement
{
    // First placement prototype: a solid block, replaced by furniture prefabs later.
    [DisallowMultipleComponent]
    public sealed class FurniturePlacement : MonoBehaviour
    {
        [SerializeField] private Collider ground;
        [SerializeField] private PlayerController player;
        [SerializeField] private Camera placementCamera;
        [SerializeField, Min(0.1f)] private float gridSize = 1f;
        [SerializeField] private Vector3 furnitureSize = new Vector3(2f, 1f, 1f);

        private GameObject preview;
        private Material previewMaterial;
        private Material furnitureMaterial;
        private bool editing;
        private bool restorePlayer;
        private int quarterTurns;

        private void Awake()
        {
            if (placementCamera == null)
            {
                placementCamera = Camera.main;
            }
            if (player == null)
            {
                player = FindAnyObjectByType<PlayerController>();
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (keyboard == null || mouse == null)
            {
                EndPlacement();
                return;
            }

            if (keyboard.bKey.wasPressedThisFrame)
            {
                if (editing) EndPlacement();
                else BeginPlacement();
                return;
            }
            if (!editing) return;

            if (keyboard.escapeKey.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
            {
                EndPlacement();
                return;
            }
            if (ground == null || placementCamera == null || player == null)
            {
                EndPlacement();
                return;
            }
            if (keyboard.rKey.wasPressedThisFrame)
            {
                quarterTurns = (quarterTurns + 1) % 4;
            }

            Ray ray = placementCamera.ScreenPointToRay(mouse.position.ReadValue());
            if (!ground.Raycast(ray, out RaycastHit hit, 500f) || hit.normal.y < 0.99f)
            {
                preview.SetActive(false);
                return;
            }

            float step = Mathf.Max(0.1f, gridSize);
            Vector3 center = new Vector3(
                Mathf.Round(hit.point.x / step) * step,
                hit.point.y + furnitureSize.y * 0.5f,
                Mathf.Round(hit.point.z / step) * step);
            Quaternion rotation = Quaternion.Euler(0f, quarterTurns * 90f, 0f);
            preview.transform.SetPositionAndRotation(center, rotation);
            preview.SetActive(true);

            bool valid = HasGroundSupport(center, rotation);
            Vector3 halfExtents = furnitureSize * 0.5f - Vector3.one * 0.01f;
            Physics.SyncTransforms();
            foreach (Collider obstacle in Physics.OverlapBox(
                center, halfExtents, rotation, ~0, QueryTriggerInteraction.Ignore))
            {
                if (obstacle != ground)
                {
                    valid = false;
                    break;
                }
            }
            previewMaterial.color = valid ? new Color(0.25f, 0.9f, 0.4f) : new Color(1f, 0.25f, 0.25f);

            if (valid && mouse.leftButton.wasPressedThisFrame)
            {
                GameObject furniture = GameObject.CreatePrimitive(PrimitiveType.Cube);
                furniture.name = "FurnitureBlock";
                furniture.transform.SetParent(transform, true);
                furniture.transform.SetPositionAndRotation(center, rotation);
                furniture.transform.localScale = furnitureSize;
                furniture.GetComponent<Renderer>().sharedMaterial = furnitureMaterial;
                // Make this collider visible to the next overlap query immediately.
                Physics.SyncTransforms();
            }
        }

        private void BeginPlacement()
        {
            if (ground == null || player == null || placementCamera == null
                || !ground.enabled || ground.isTrigger || !ground.gameObject.activeInHierarchy
                || furnitureSize.x < 0.1f || furnitureSize.y < 0.1f || furnitureSize.z < 0.1f)
            {
                Debug.LogWarning("Furniture Placement: assign Ground, Player and a camera; use positive furniture dimensions.", this);
                return;
            }
            if (preview == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                {
                    Debug.LogError("Furniture Placement: URP Lit shader was not found.", this);
                    return;
                }
                previewMaterial = new Material(shader);
                furnitureMaterial = new Material(shader) { color = new Color(0.65f, 0.42f, 0.23f) };
                preview = GameObject.CreatePrimitive(PrimitiveType.Cube);
                preview.name = "FurniturePreview";
                preview.transform.SetParent(transform, true);
                preview.transform.localScale = furnitureSize;
                preview.GetComponent<Collider>().enabled = false;
                preview.GetComponent<Renderer>().sharedMaterial = previewMaterial;
                preview.SetActive(false);
            }
            quarterTurns = 0;
            restorePlayer = player.enabled;
            player.enabled = false;
            editing = true;
        }

        private bool HasGroundSupport(Vector3 center, Quaternion rotation)
        {
            // Check the center and four inset corners on the same flat floor.
            for (int i = 0; i < 5; i++)
            {
                Vector3 corner = i == 0 ? Vector3.zero : new Vector3(
                    ((i - 1) % 2 == 0 ? -1f : 1f) * (furnitureSize.x * 0.5f - 0.01f),
                    0f,
                    (i <= 2 ? -1f : 1f) * (furnitureSize.z * 0.5f - 0.01f));
                Vector3 bottom = center + rotation * corner - Vector3.up * (furnitureSize.y * 0.5f);
                if (!ground.Raycast(new Ray(bottom + Vector3.up * 0.1f, Vector3.down), out RaycastHit hit, 0.2f)
                    || hit.normal.y < 0.99f || Mathf.Abs(hit.point.y - bottom.y) > 0.02f)
                {
                    return false;
                }
            }
            return true;
        }

        private void EndPlacement()
        {
            if (editing && player != null) player.enabled = restorePlayer;
            editing = false;
            if (preview != null) preview.SetActive(false);
        }

        private void OnDisable() => EndPlacement();

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) EndPlacement();
        }

        private void OnDestroy()
        {
            if (previewMaterial != null) Destroy(previewMaterial);
            if (furnitureMaterial != null) Destroy(furnitureMaterial);
        }
    }
}
