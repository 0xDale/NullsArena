using System;
using UnityEngine;

// Здоровье. Одно на всех: игрок, враги, разбиваемые ящики.
public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private AudioClip hurtSound;

    public int Current { get; private set; }
    public int Max => maxHealth;
    public bool IsDead => Current <= 0;
    public bool IsBlocking { get; set; }     // в блоке урон в 4 раза меньше
    public bool IsInvincible { get; set; }   // во время кувырка не бьют

    public event Action OnChanged;            // для полоски здоровья
    public event Action<Vector3> OnDamaged;   // откуда ударили (для анимации и отлёта)
    public event Action OnDied;

    private void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int damage, Vector3 fromPoint)
    {
        if (IsDead || IsInvincible) { return; }

        if (IsBlocking) { damage = Mathf.Max(1, damage / 4); }

        Current = Mathf.Max(0, Current - damage);
        OnChanged?.Invoke();
        OnDamaged?.Invoke(fromPoint);
        if (hurtSound != null) { SoundFX.Play(hurtSound, transform.position); }

        if (Current == 0) { OnDied?.Invoke(); }
    }

    public void Heal(int amount)
    {
        if (IsDead) { return; }
        Current = Mathf.Min(Current + amount, maxHealth);
        OnChanged?.Invoke();
    }

    // Враги на поздних волнах крепче. И загрузка сохранения задаёт здоровье.
    public void SetMax(int max, int current)
    {
        maxHealth = max;
        Current = Mathf.Clamp(current, 1, max);
        OnChanged?.Invoke();
    }
}
