using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private AudioClip hurtClip;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        // 1. Update all state first
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        IsDead = CurrentHealth == 0;

        // 2. Gameplay-critical events before presentation/audio
        if (IsDead) OnDied?.Invoke();

        // 3. Presentation & audio
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(hurtClip);
    }
}
