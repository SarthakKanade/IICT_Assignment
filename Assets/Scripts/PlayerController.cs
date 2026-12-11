using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraPivot;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.2f;
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float gravity = -11f;

    [Header("Camera Look")]
    [SerializeField] private float lookSensitivity = 0.15f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 55f;

    private CharacterController controller;
    private Animator animator;
    private Transform knightModel;
    private PlayerInputActions inputActions;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 moveDirection;
    private float verticalVelocity;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        knightModel = animator != null ? animator.transform : null;
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    private void Update()
    {
        ReadInput();
        OrbitCamera();
        MovePlayer();
        UpdateAnimation();
    }

    private void ReadInput()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        lookInput = inputActions.Player.Look.ReadValue<Vector2>();
    }

    private void OrbitCamera()
    {
        if (cameraPivot == null) return;

        yaw += lookInput.x * lookSensitivity;
        pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, minPitch, maxPitch);

        cameraPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void MovePlayer()
    {
        Transform basis = cameraPivot != null ? cameraPivot : transform;
        Vector3 forward = Vector3.ProjectOnPlane(basis.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(basis.right, Vector3.up).normalized;

        moveDirection = Vector3.ClampMagnitude((forward * moveInput.y) + (right * moveInput.x), 1f);

        // Small downward force keeps CharacterController grounded on slopes
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (controller.isGrounded && inputActions.Player.Jump.WasPressedThisFrame())
        {
            verticalVelocity = jumpForce;
            if (animator != null) animator.SetTrigger("Jump");
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = (moveDirection * moveSpeed) + (Vector3.up * verticalVelocity);
        controller.Move(velocity * Time.deltaTime);

        if (knightModel != null && moveDirection != Vector3.zero)
        {
            knightModel.forward = Vector3.Slerp(knightModel.forward, moveDirection, turnSpeed * Time.deltaTime);
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", moveDirection.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool("IsGrounded", controller.isGrounded);
    }
}
