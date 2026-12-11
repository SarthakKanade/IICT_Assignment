using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Chase, Attack, Dead }

    [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackRange = 0.9f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private LayerMask playerLayer;

    private NavMeshAgent agent;
    private Health health;
    private Animator animator;
    private Collider enemyCollider;
    private Transform player;
    private Health playerHealth;

    private State currentState = State.Chase;
    private float nextAttackTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();
        enemyCollider = GetComponent<Collider>();

        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            player = playerController.transform;
            playerHealth = playerController.GetComponent<Health>();
        }
    }

    private void OnEnable()
    {
        health.OnDied += Die;
    }

    private void OnDisable()
    {
        health.OnDied -= Die;
    }

    private void Update()
    {
        if (currentState == State.Dead || player == null) return;

        if (playerHealth != null && playerHealth.IsDead)
        {
            StopMoving();
            return;
        }

        switch (currentState)
        {
            case State.Chase:
                ChasePlayer();
                break;
            case State.Attack:
                AttackPlayer();
                break;
        }
    }

    private void ChasePlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange)
        {
            currentState = State.Attack;
            return;
        }

        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }

        UpdateMoveAnimation();
    }

    private void AttackPlayer()
    {
        StopMoving();
        FacePlayer();

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > attackRange * 1.2f)
        {
            currentState = State.Chase;
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            SwingBlade();
        }
    }

    private void SwingBlade()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
    }

    public void DealDamage()
    {
        if (currentState == State.Dead || player == null) return;

        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.6f, attackRange * 1.05f, playerLayer);
        foreach (Collider hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(attackDamage);
                break;
            }
        }
    }

    private void StopMoving()
    {
        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
        }
    }

    private void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir == Vector3.zero) return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
    }

    private void UpdateMoveAnimation()
    {
        if (animator == null) return;

        float normalizedSpeed = agent.speed > 0f ? agent.velocity.magnitude / agent.speed : 0f;
        animator.SetFloat("Speed", normalizedSpeed);
    }

    private void Die()
    {
        currentState = State.Dead;

        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }
        agent.enabled = false;

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        Destroy(gameObject, 2f);
    }
}
