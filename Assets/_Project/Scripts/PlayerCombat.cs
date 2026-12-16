using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Бой игрока.
// ЛКМ — серия из 3 ударов (комбо): Jab -> Cross -> Side Kick (добивающий, отбрасывает).
// ПКМ — тяжёлый удар ногой. Q — подсечка вокруг себя. F (держать) — блок.
// Урон наносим не сразу, а в момент, когда в анимации рука/нога долетает до цели.
public class PlayerCombat : MonoBehaviour
{
    // Описание одного удара: какая анимация, урон, когда попадает, сколько длится.
    private struct AttackInfo
    {
        public string trigger;
        public int damage;
        public float hitDelay;
        public float totalTime;
        public float knockback; // насколько отбросить врага (0 — не отбрасывать)

        public AttackInfo(string trigger, int damage, float hitDelay, float totalTime, float knockback)
        {
            this.trigger = trigger;
            this.damage = damage;
            this.hitDelay = hitDelay;
            this.totalTime = totalTime;
            this.knockback = knockback;
        }
    }

    // Цепочка комбо для ЛКМ.
    private readonly AttackInfo[] combo =
    {
        new AttackInfo("Punch",    10, 0.28f, 0.45f, 0f),
        new AttackInfo("Cross",    15, 0.36f, 0.55f, 0f),
        new AttackInfo("SideKick", 25, 0.42f, 0.80f, 4f),
    };
    private readonly AttackInfo heavyKick = new AttackInfo("Kick", 20, 0.5f, 0.9f, 2f);

    [SerializeField] private float hitRange = 1.0f;     // насколько далеко перед собой бьём
    [SerializeField] private float hitRadius = 1.0f;
    [SerializeField] private float comboWindow = 0.5f;  // сколько секунд после удара можно продолжить серию
    [SerializeField] private int sweepDamage = 15;
    [SerializeField] private float sweepRadius = 2.2f;
    [SerializeField] private float sweepCooldown = 4f;
    [SerializeField] private float pushForce = 6f;      // как сильно отлетают ящики
    [SerializeField] private AudioClip swingSound;
    [SerializeField] private AudioClip hitSound;

    public float DamageMultiplier { get; set; } = 1f; // предмет "Power Glove" удваивает урон
    public float SweepReadyIn => Mathf.Max(0f, nextSweepTime - Time.time); // для HUD

    private PlayerMovement movement;
    private Health health;
    private Animator animator;
    private bool isAttacking;
    private int comboStep;          // какой удар серии следующий (0, 1, 2)
    private float comboResetTime;   // после этого времени серия начинается заново
    private bool queuedPunch;       // нажали ЛКМ во время удара — продолжим серию
    private float nextSweepTime;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();
        health.OnDamaged += OnHurt;
        health.OnDied += OnDeath;
    }

    private void Update()
    {
        if (health.IsDead || Time.timeScale == 0f) { return; }

        // Блок: пока держим F — стоим и почти не получаем урон.
        bool block = Keyboard.current.fKey.isPressed && !isAttacking;
        health.IsBlocking = block;
        animator.SetBool("Block", block);

        // Во время кувырка нас не достать.
        health.IsInvincible = movement.IsRolling;

        movement.CanMove = !isAttacking && !block;

        // Нажали ЛКМ во время удара — запоминаем, чтобы сразу продолжить серию.
        if (isAttacking && Mouse.current.leftButton.wasPressedThisFrame) { queuedPunch = true; }

        if (isAttacking || block || movement.IsRolling) { return; }

        // Долго не били — серия сбрасывается.
        if (Time.time > comboResetTime) { comboStep = 0; }

        if (Mouse.current.leftButton.wasPressedThisFrame || queuedPunch)
        {
            queuedPunch = false;
            StartCoroutine(Attack(combo[comboStep]));
            if (comboStep == combo.Length - 1) { GameMessage.Show("COMBO x3!"); }
            comboStep = (comboStep + 1) % combo.Length;
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            comboStep = 0;
            StartCoroutine(Attack(heavyKick));
        }
        else if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (Time.time >= nextSweepTime) { StartCoroutine(Sweep()); }
            else { GameMessage.Show("SWEEP: " + Mathf.CeilToInt(SweepReadyIn) + "s"); }
        }
    }

    // Корутина: запускаем анимацию, ждём момент удара, бьём, ждём конца.
    private IEnumerator Attack(AttackInfo info)
    {
        isAttacking = true;
        TurnToNearestEnemy();
        PlayTrigger(info.trigger);
        PlaySound(swingSound);

        yield return new WaitForSeconds(info.hitDelay);
        Vector3 center = transform.position + transform.forward * hitRange + Vector3.up;
        DealDamage(center, hitRadius, Mathf.RoundToInt(info.damage * DamageMultiplier), info.knockback);

        yield return new WaitForSeconds(info.totalTime - info.hitDelay);
        isAttacking = false;
        comboResetTime = Time.time + comboWindow;
    }

    // Подсечка: бьёт всех вокруг и оглушает.
    private IEnumerator Sweep()
    {
        isAttacking = true;
        comboStep = 0;
        nextSweepTime = Time.time + sweepCooldown;
        PlayTrigger("Sweep");
        PlaySound(swingSound);

        yield return new WaitForSeconds(0.5f);
        DealDamage(transform.position + Vector3.up * 0.5f, sweepRadius, Mathf.RoundToInt(sweepDamage * DamageMultiplier), 1.5f);

        yield return new WaitForSeconds(0.4f);
        isAttacking = false;
    }

    // Сбрасываем старые триггеры ударов, иначе аниматор может проиграть "застрявший" удар позже.
    private void PlayTrigger(string trigger)
    {
        string[] all = { "Punch", "Cross", "SideKick", "Kick", "Sweep" };
        foreach (string t in all) { animator.ResetTrigger(t); }
        animator.SetTrigger(trigger);
    }

    private void DealDamage(Vector3 center, float radius, int damage, float knockback)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius);

        // Один враг может состоять из нескольких коллайдеров — бьём каждого один раз.
        HashSet<Health> alreadyHit = new HashSet<Health>();

        foreach (Collider col in hits)
        {
            if (col.transform.root == transform) { continue; } // себя не бьём

            Health target = col.GetComponentInParent<Health>();
            if (target != null && !alreadyHit.Contains(target))
            {
                alreadyHit.Add(target);
                target.TakeDamage(damage, transform.position);
                PlaySound(hitSound);

                // Отбрасываем врага от игрока.
                EnemyAI enemy = target.GetComponent<EnemyAI>();
                if (enemy != null && knockback > 0f)
                {
                    Vector3 dir = target.transform.position - transform.position;
                    dir.y = 0;
                    enemy.Knockback(dir.normalized, knockback);
                }
            }

            // Физика: ящики и бочки отлетают от удара.
            Rigidbody body = col.attachedRigidbody;
            if (body != null && !body.isKinematic && body != GetComponent<Rigidbody>())
            {
                body.AddForce((transform.forward + Vector3.up * 0.3f) * pushForce, ForceMode.Impulse);
            }
        }
    }

    // Небольшая помощь в прицеливании: поворачиваемся к ближайшему врагу рядом.
    private void TurnToNearestEnemy()
    {
        float best = 2.5f;
        Transform nearest = null;
        foreach (Collider col in Physics.OverlapSphere(transform.position, best))
        {
            if (!col.CompareTag("Enemy")) { continue; }
            float d = Vector3.Distance(transform.position, col.transform.position);
            if (d < best) { best = d; nearest = col.transform; }
        }
        if (nearest != null) { movement.FaceTowards(nearest.position); }
    }

    private void OnHurt(Vector3 from)
    {
        if (!health.IsBlocking && !health.IsDead) { animator.SetTrigger("Hit"); }
    }

    private void OnDeath()
    {
        animator.SetTrigger("Die");
        movement.CanMove = false;
        health.IsBlocking = false;
        animator.SetBool("Block", false);
        StopAllCoroutines();
        enabled = false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null) { SoundFX.Play(clip, transform.position); }
    }

    // В окне Scene рисуем зону удара и зону подсечки.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward * hitRange + Vector3.up, hitRadius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, sweepRadius);
    }
}
