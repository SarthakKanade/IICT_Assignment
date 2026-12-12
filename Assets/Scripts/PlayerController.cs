using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerCombat), typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform model;
    [SerializeField] private Animator animator;
    [SerializeField] private float moveSpeed = 3.2f;
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float gravity = -11f;
    [SerializeField] private float fallKillY = -5f;

    private CharacterController controller;
    private PlayerCombat combat;
    private Health health;
    private PlayerInputActions input;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        combat = GetComponent<PlayerCombat>();
        health = GetComponent<Health>();
        input = new PlayerInputActions();
    }

    private void OnEnable()
    {
        input.Player.Enable();
        health.OnDied += Die;
    }

    private void OnDisable()
    {
        input.Player.Disable();
        health.OnDied -= Die;
    }

    private void OnDestroy()
    {
        input.Dispose();
    }

    private void Update()
    {
        if (transform.position.y < fallKillY)
        {
            health.TakeDamage(health.CurrentHealth);
            return;
        }

        Vector2 moveInput = input.Player.Move.ReadValue<Vector2>();
        Move(moveInput);

        if (input.Player.Attack.WasPressedThisFrame())
        {
            combat.TryAttack();
        }
    }

    private void Move(Vector2 moveInput)
    {
        Vector3 forward = Vector3.ProjectOnPlane(cameraPivot.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraPivot.right, Vector3.up).normalized;
        Vector3 direction = Vector3.ClampMagnitude(forward * moveInput.y + right * moveInput.x, 1f);

        if (direction != Vector3.zero)
        {
            model.forward = Vector3.Slerp(model.forward, direction, turnSpeed * Time.deltaTime);
        }

        if (controller.isGrounded)
        {
            verticalVelocity = input.Player.Jump.WasPressedThisFrame() ? jumpForce : -2f;
            if (verticalVelocity > 0f) animator.SetTrigger("Jump");
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        controller.Move((direction * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);
        animator.SetFloat("Speed", direction.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool("IsGrounded", controller.isGrounded);
    }

    private void Die()
    {
        animator.SetTrigger("Die");
        enabled = false;
    }
}
