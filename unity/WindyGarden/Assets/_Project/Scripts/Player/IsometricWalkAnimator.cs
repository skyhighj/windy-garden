using UnityEngine;

namespace WindyGarden.Player
{
    [DefaultExecutionOrder(110)]
    [RequireComponent(typeof(SpriteRenderer))]
    [DisallowMultipleComponent]
    public sealed class IsometricWalkAnimator : MonoBehaviour
    {
        [SerializeField] private Texture2D spriteSheet;
        [SerializeField] private Transform movementRoot;
        [SerializeField] private Vector2[] framePivots = new Vector2[16];
        [SerializeField, Min(1f)] private float pixelsPerUnit = 140f;
        [SerializeField, Min(1f)] private float framesPerSecond = 8f;
        [SerializeField] private Texture2D idleSpriteSheet;
        [SerializeField] private Vector2[] idleFramePivots = new Vector2[16];
        [SerializeField, Min(1f)] private float idlePixelsPerUnit = 140f;
        [SerializeField, Min(0.5f)] private float idleCycleDuration = 3.2f;
        [SerializeField] private Texture2D frontIdleSpriteSheet;
        [SerializeField] private Vector2[] frontIdlePivots = new Vector2[4];
        [SerializeField, Min(1f)] private float frontIdlePixelsPerUnit = 140f;
        [SerializeField, Min(0f)] private float frontFacingDelay = 5f;

        private readonly Sprite[] frames = new Sprite[16];
        private readonly Sprite[] idleFrames = new Sprite[16];
        private readonly Sprite[] frontIdleFrames = new Sprite[4];
        private PlayerController player;
        private SpriteRenderer spriteRenderer;
        private Camera viewCamera;
        private Vector3 previousPosition;
        private float animationTime;
        private float idleTime;
        private bool wasWalking;
        private float noInputTime;
        private float frontIdleTime;
        private bool wasFrontFacing;
        private bool faceRight = true;
        private bool faceBack;
        private int previousRow = -1;

        public static Rect FrameRect(int width, int height, int index, int columns = 4, int rows = 4)
        {
            int column = index % columns;
            int rowFromBottom = rows - 1 - index / columns;
            int x = Mathf.RoundToInt(column * width / (float)columns);
            int y = Mathf.RoundToInt(rowFromBottom * height / (float)rows);
            int right = Mathf.RoundToInt((column + 1) * width / (float)columns);
            int top = Mathf.RoundToInt((rowFromBottom + 1) * height / (float)rows);
            return new Rect(x, y, right - x, top - y);
        }

        public void Configure(Texture2D sheet, Transform root, Vector2[] pivots, float pixelScale)
        {
            spriteSheet = sheet;
            movementRoot = root;
            framePivots = pivots;
            pixelsPerUnit = pixelScale;
        }

        public void ConfigureIdle(Texture2D sheet, Vector2[] pivots, float pixelScale)
        {
            idleSpriteSheet = sheet;
            idleFramePivots = pivots;
            idlePixelsPerUnit = pixelScale;
        }

        public void ConfigureFrontIdle(Texture2D sheet, Vector2[] pivots, float pixelScale)
        {
            frontIdleSpriteSheet = sheet;
            frontIdlePivots = pivots;
            frontIdlePixelsPerUnit = pixelScale;
        }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (movementRoot != null) player = movementRoot.GetComponent<PlayerController>();
            if (spriteSheet == null || movementRoot == null || framePivots == null || framePivots.Length != 16)
            {
                Debug.LogError("Apply the isometric character from Tools > Windy Garden first.", this);
                enabled = false;
                return;
            }
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = Sprite.Create(spriteSheet,
                    FrameRect(spriteSheet.width, spriteSheet.height, i), framePivots[i], pixelsPerUnit,
                    0, SpriteMeshType.FullRect);
                frames[i].name = "CharacterWalk_" + i;
            }
            if (idleSpriteSheet != null && idleFramePivots != null && idleFramePivots.Length == 16)
            {
                for (int i = 0; i < idleFrames.Length; i++)
                {
                    idleFrames[i] = Sprite.Create(idleSpriteSheet,
                        FrameRect(idleSpriteSheet.width, idleSpriteSheet.height, i),
                        idleFramePivots[i], idlePixelsPerUnit, 0, SpriteMeshType.FullRect);
                    idleFrames[i].name = "CharacterIdle_" + i;
                }
            }
            if (frontIdleSpriteSheet != null && frontIdlePivots != null && frontIdlePivots.Length == 4)
            {
                for (int i = 0; i < frontIdleFrames.Length; i++)
                {
                    frontIdleFrames[i] = Sprite.Create(frontIdleSpriteSheet,
                        FrameRect(frontIdleSpriteSheet.width, frontIdleSpriteSheet.height, i, 2, 2),
                        frontIdlePivots[i], frontIdlePixelsPerUnit, 0, SpriteMeshType.FullRect);
                    frontIdleFrames[i].name = "CharacterFrontIdle_" + i;
                }
            }
        }

        private void OnEnable()
        {
            if (movementRoot != null) previousPosition = movementRoot.position;
            animationTime = 0f;
            idleTime = 0f;
            wasWalking = false;
            noInputTime = 0f;
            frontIdleTime = 0f;
            wasFrontFacing = false;
        }

        private void LateUpdate()
        {
            if (movementRoot == null) return;
            if (viewCamera == null) viewCamera = Camera.main;
            Vector3 movement = movementRoot.position - previousPosition;
            previousPosition = movementRoot.position;
            movement.y = 0f;
            bool walking = Time.deltaTime > 0f && movement.magnitude / Time.deltaTime > 0.03f;
            // Holding movement against a wall is still input: do not turn to the viewer.
            bool hasInput = player != null && player.HasMovementInput;
            noInputTime = walking || hasInput ? 0f : noInputTime + Time.deltaTime;
            bool frontFacing = !walking && !hasInput && noInputTime >= frontFacingDelay
                && frontIdleFrames[0] != null;
            if (!frontFacing || !wasFrontFacing) frontIdleTime = 0f;
            if (walking && viewCamera != null)
            {
                Vector3 forward = Vector3.ProjectOnPlane(viewCamera.transform.forward, Vector3.up).normalized;
                Vector3 right = Vector3.Cross(Vector3.up, forward);
                Vector3 direction = movement.normalized;
                float horizontal = Vector3.Dot(direction, right);
                float vertical = Vector3.Dot(direction, forward);
                // Preserve the other facing axis for straight screen-axis movement.
                if (Mathf.Abs(horizontal) > 0.1f) faceRight = horizontal > 0f;
                if (Mathf.Abs(vertical) > 0.1f) faceBack = vertical > 0f;
            }
            int row = faceBack ? (faceRight ? 2 : 3) : (faceRight ? 0 : 1);
            if (row != previousRow || walking != wasWalking) animationTime = 0f;
            previousRow = row;
            if (walking)
            {
                animationTime += Time.deltaTime;
                idleTime = 0f;
                int column = Mathf.FloorToInt(animationTime * framesPerSecond) % 4;
                spriteRenderer.sprite = frames[row * 4 + column];
            }
            else if (frontFacing)
            {
                float duration = Mathf.Max(0.5f, idleCycleDuration);
                spriteRenderer.sprite = frontIdleFrames[IdleColumn(frontIdleTime / duration)];
                frontIdleTime = Mathf.Repeat(frontIdleTime + Time.deltaTime, duration);
            }
            else if (idleFrames[0] != null)
            {
                // Slow breathing and breeze, with only a short closed-eye frame.
                float phase = idleTime / Mathf.Max(0.5f, idleCycleDuration);
                spriteRenderer.sprite = idleFrames[row * 4 + IdleColumn(phase)];
                idleTime = Mathf.Repeat(idleTime + Time.deltaTime, Mathf.Max(0.5f, idleCycleDuration));
            }
            else
            {
                spriteRenderer.sprite = frames[row * 4 + 1];
            }
            wasWalking = walking;
            wasFrontFacing = frontFacing;
        }

        public static int IdleColumn(float phase)
        {
            phase = Mathf.Repeat(phase, 1f);
            if (phase < 0.32f) return 0;
            if (phase < 0.61f) return 1;
            if (phase < 0.66f) return 2;
            return 3;
        }

        private void OnDestroy()
        {
            foreach (Sprite frame in frames)
                if (frame != null) Destroy(frame);
            foreach (Sprite frame in idleFrames)
                if (frame != null) Destroy(frame);
            foreach (Sprite frame in frontIdleFrames)
                if (frame != null) Destroy(frame);
        }
    }
}
