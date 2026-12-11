using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.6f;
    [SerializeField] private float attackRange = 0.6f;
    [SerializeField] private float hitRadius = 0.5f;
    [SerializeField] private LayerMask enemyLayer;

    private Transform model;
    private float nextAttackTime;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        model = animator != null ? animator.transform : transform;
    }

    public void TryAttack()
    {
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;
        if (animator != null) animator.SetTrigger("Attack");
    }

    public void DealDamage()
    {
        Collider[] hits = Physics.OverlapSphere(GetHitPoint(), hitRadius, enemyLayer);
        var alreadyHit = new HashSet<IDamageable>();

        foreach (Collider hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target != null && alreadyHit.Add(target))
            {
                target.TakeDamage(attackDamage);
            }
        }
    }

    private Vector3 GetHitPoint()
    {
        Transform facing = model != null ? model : transform;
        return transform.position + (Vector3.up * 0.6f) + (facing.forward * attackRange);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetHitPoint(), hitRadius);
    }
}
