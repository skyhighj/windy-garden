using UnityEngine;

namespace WindyGarden.Player
{
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CharacterBillboard : MonoBehaviour
    {
        private Camera viewCamera;

        private void LateUpdate()
        {
            if (viewCamera == null) viewCamera = Camera.main;
            if (viewCamera != null)
            {
                // Cancel the parent's movement rotation and face the camera.
                transform.rotation = viewCamera.transform.rotation;
            }
        }
    }
}
