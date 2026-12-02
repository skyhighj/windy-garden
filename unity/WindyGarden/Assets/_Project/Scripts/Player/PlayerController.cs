using UnityEngine;
using UnityEngine.InputSystem;

namespace WindyGarden.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;
        [SerializeField, Min(0f)] private float turnSpeed = 720f;
        [SerializeField] private Transform movementCamera;

        private CharacterController controller;
        private InputAction moveAction;
        private float verticalSpeed;

        public bool HasMovementInput => isActiveAndEnabled && moveAction != null
            && moveAction.ReadValue<Vector2>().sqrMagnitude > 0.001f;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (movementCamera == null && Camera.main != null)
            {
                movementCamera = Camera.main.transform;
            }

            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
        }

        private void OnEnable()
        {
            moveAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            verticalSpeed = 0f;
        }

        private void OnDestroy()
        {
            moveAction?.Dispose();
        }

        private void Update()
        {
            if (!controller.enabled)
            {
                return;
            }

            Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
            Vector3 forward = Vector3.forward;
            if (movementCamera != null)
            {
                Vector3 cameraForward = Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up);
                if (cameraForward.sqrMagnitude > 0.001f)
                {
                    forward = cameraForward.normalized;
                }
            }

            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 direction = forward * input.y + right * input.x;
            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalSpeed < 0f)
            {
                verticalSpeed = -2f;
            }

            verticalSpeed += Physics.gravity.y * Time.deltaTime;
            CollisionFlags collisions = controller.Move(
                (direction * moveSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);
            if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            {
                verticalSpeed = 0f;
            }
        }
    }
}
