using UnityEngine;
using UnityEngine.InputSystem;

namespace CivilizationExchange
{
    /// <summary>
    /// Keyboard movement on the XZ plane, using the Unity Input System.
    /// Attach to a Capsule with a CharacterController (no Rigidbody required).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class TopDownPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [Min(0f)] public float moveSpeed = 5.5f;
        [Min(0f)] public float rotationSpeed = 1080f;
        public bool aimTowardMouse = true;

        [Header("References")]
        [Tooltip("Defaults to Camera.main when left empty.")]
        public Camera worldCamera;

        private CharacterController controller;
        private InputAction moveAction;
        private InputAction pointerPositionAction;
        private Vector2 moveInput;
        private const float Gravity = -20f;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            // Local actions avoid dependencies on generated input-action C# classes.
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

            pointerPositionAction = new InputAction(
                "PointerPosition", InputActionType.PassThrough, "<Pointer>/position");

            if (worldCamera == null)
                worldCamera = Camera.main;
        }

        private void OnEnable()
        {
            moveAction?.Enable();
            pointerPositionAction?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.Disable();
            pointerPositionAction?.Disable();
        }

        private void Update()
        {
            moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
            Vector3 planarVelocity = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity += Gravity * Time.deltaTime;

            Vector3 totalMovement = planarVelocity + Vector3.up * verticalVelocity;
            controller.Move(totalMovement * Time.deltaTime);

            Vector3 facing = Vector3.zero;
            if (aimTowardMouse)
            {
                if (worldCamera == null)
                    worldCamera = Camera.main;

                if (worldCamera != null)
                {
                    Ray ray = worldCamera.ScreenPointToRay(
                        pointerPositionAction.ReadValue<Vector2>());
                    Plane floor = new Plane(Vector3.up, transform.position);
                    if (floor.Raycast(ray, out float distance))
                    {
                        Vector3 point = ray.GetPoint(distance);
                        facing = point - transform.position;
                        facing.y = 0f;
                    }
                }
            }
            else
            {
                facing = planarVelocity;
            }

            if (facing.sqrMagnitude > 0.001f)
            {
                Quaternion desired = Quaternion.LookRotation(facing.normalized);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, desired, rotationSpeed * Time.deltaTime);
            }
        }

        private void OnDestroy()
        {
            moveAction?.Dispose();
            pointerPositionAction?.Dispose();
        }
    }
}
