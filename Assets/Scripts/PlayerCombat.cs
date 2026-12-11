using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float attackCooldown = 0.6f;

    private Animator animator;
    private PlayerInputActions inputActions;
    private float nextAttackTime;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    private void Update()
    {
        HandleAttack();
    }

    private void HandleAttack()
    {
        if (Time.time < nextAttackTime) return;
        if (!inputActions.Player.Attack.WasPressedThisFrame()) return;

        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
    }
}
