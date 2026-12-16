using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Враг-боец с NavMesh. Состояния:
// Patrol — бродит по арене; Chase — увидел игрока и бежит к нему;
// Attack — рядом с игроком, бьёт; Dead — нокаут.
[RequireComponent(typeof(NavMeshAgent), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack, Dead }

    [SerializeField] private float sightRange = 10f;   // с какого расстояния замечает игрока
    [SerializeField] private float attackRange = 1.4f;
    [SerializeField] private float attackCooldown = 1.6f;
    [SerializeField] private int damage = 8;
    [SerializeField] private float patrolRadius = 8f;
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private GameObject[] dropItems;   // что может выпасть после нокаута
    [SerializeField] [Range(0, 1)] private float dropChance = 0.4f;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip koSound;

    public State CurrentState { get; private set; } = State.Patrol;
    public System.Action OnKnockedOut; // WaveManager считает, сколько врагов осталось

    private NavMeshAgent agent;
    private Health health;
    private Animator animator;
    private Transform player;
    private Health playerHealth;
    private float nextAttackTime;
    private float stunnedUntil;
    private Vector3 home;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();
        health.OnDamaged += OnHurt;
        health.OnDied += OnDeath;
    }

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        player = p.transform;
        playerHealth = p.GetComponent<Health>();
        home = transform.position;
        PickPatrolPoint();
    }

    // Волна задаёт силу врага.
    public void Setup(int hp, int dmg, float speed)
    {
        health.SetMax(hp, hp);
        damage = dmg;
        runSpeed = speed;
    }

    private void Update()
    {
        if (CurrentState == State.Dead) { return; }

        // Аниматору — скорость (0 стоим, 0.5 идём, 1 бежим).
        animator.SetFloat("Speed", agent.velocity.magnitude / runSpeed);

        // После удара враг на секунду "оглушён".
        if (Time.time < stunnedUntil) { agent.isStopped = true; return; }
        agent.isStopped = false;

        float distance = Vector3.Distance(transform.position, player.position);
        bool playerAlive = !playerHealth.IsDead;

        // Выбираем состояние.
        if (!playerAlive) { CurrentState = State.Patrol; }
        else if (distance <= attackRange) { CurrentState = State.Attack; }
        else if (distance <= sightRange) { CurrentState = State.Chase; }
        else if (CurrentState != State.Patrol) { CurrentState = State.Patrol; PickPatrolPoint(); }

        switch (CurrentState)
        {
            case State.Patrol:
                agent.speed = walkSpeed;
                // Дошли до точки — выбираем новую.
                if (!agent.pathPending && agent.remainingDistance < 0.5f) { PickPatrolPoint(); }
                break;

            case State.Chase:
                agent.speed = runSpeed;
                agent.SetDestination(player.position);
                break;

            case State.Attack:
                agent.ResetPath();
                FacePlayer();
                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + attackCooldown;
                    StartCoroutine(AttackRoutine());
                }
                break;
        }
    }

    private IEnumerator AttackRoutine()
    {
        // Случайный удар из трёх.
        string[] attacks = { "Punch", "Cross", "Kick" };
        animator.SetTrigger(attacks[Random.Range(0, attacks.Length)]);
        yield return new WaitForSeconds(0.4f); // момент, когда удар долетает

        // Если игрок всё ещё рядом и мы живы — попали.
        if (CurrentState != State.Dead && Vector3.Distance(transform.position, player.position) <= attackRange + 0.3f)
        {
            playerHealth.TakeDamage(damage, transform.position);
            if (hitSound != null) { SoundFX.Play(hitSound, transform.position); }
        }
    }

    // Случайная точка на NavMesh рядом с домом.
    private void PickPatrolPoint()
    {
        Vector3 random = home + Random.insideUnitSphere * patrolRadius;
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
        }
    }

    private void OnHurt(Vector3 from)
    {
        if (health.IsDead) { return; }
        animator.SetTrigger("Hit");
        stunnedUntil = Time.time + 0.6f;
        CurrentState = State.Chase; // ударили — точно заметил игрока
    }

    // Отбрасывание от сильного удара: двигаем агента назад несколько кадров.
    public void Knockback(Vector3 direction, float distance)
    {
        if (CurrentState == State.Dead || !agent.enabled) { return; }
        StartCoroutine(KnockbackRoutine(direction, distance));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float distance)
    {
        stunnedUntil = Time.time + 0.9f;
        float time = 0.25f;
        float t = 0f;
        while (t < time && agent.enabled)
        {
            agent.Move(direction * (distance / time) * Time.deltaTime);
            t += Time.deltaTime;
            yield return null;
        }
    }

    private void OnDeath()
    {
        CurrentState = State.Dead;
        StopAllCoroutines();
        animator.SetTrigger("Die");
        agent.enabled = false;
        GetComponent<Collider>().enabled = false;
        if (koSound != null) { SoundFX.Play(koSound, transform.position); }

        // Иногда выпадает предмет.
        if (dropItems.Length > 0 && Random.value < dropChance)
        {
            GameObject item = dropItems[Random.Range(0, dropItems.Length)];
            Instantiate(item, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }

        OnKnockedOut?.Invoke();
        Destroy(gameObject, 5f); // лежит 5 секунд и исчезает
    }

    // В окне Scene видно, на каком расстоянии враг замечает игрока.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
