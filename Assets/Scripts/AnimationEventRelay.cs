using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    private PlayerCombat playerCombat;
    private EnemyAI enemyAI;

    private void Awake()
    {
        playerCombat = GetComponentInParent<PlayerCombat>();
        enemyAI = GetComponentInParent<EnemyAI>();
    }

    public void OnAttackHit()
    {
        if (playerCombat != null)
        {
            playerCombat.DealDamage();
        }
        else if (enemyAI != null)
        {
            enemyAI.DealDamage();
        }
    }
}
