using UnityEngine;
using UnityEngine.InputSystem;

// Движение игрока в 3D: WASD относительно камеры, Shift — бег, Space — прыжок, Ctrl — кувырок.
// Двигаем через Rigidbody, поэтому игрок толкает ящики и не проходит сквозь стены.
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float rollSpeed = 8f;
    [SerializeField] private float rollTime = 0.7f;
    [SerializeField] private float turnSpeed = 12f;

    public bool IsRolling { get; private set; }
    public bool CanMove { get; set; } = true; // во время удара боец стоит на месте
    public float SpeedBoost { get; set; } = 1f; // предмет "Energy" ускоряет

    private Rigidbody rb;
    private Animator animator;
    private Health health;
    private Vector3 moveDirection;
    private bool isRunning;
    private float rollEndTime;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // поворачиваем сами, физика не должна валить игрока
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        animator = GetComponentInChildren<Animator>();
        health = GetComponent<Health>();
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;

        // Нокаут: никакого управления, персонаж лежит.
        if (health != null && health.IsDead)
        {
            moveDirection = Vector3.zero;
            IsRolling = false;
            animator.SetFloat("Speed", 0f);
            return;
        }

        // Собираем направление из клавиш.
        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) { input.y += 1; }
        if (kb.sKey.isPressed) { input.y -= 1; }
        if (kb.dKey.isPressed) { input.x += 1; }
        if (kb.aKey.isPressed) { input.x -= 1; }
        input = Vector2.ClampMagnitude(input, 1f);

        // "Вперёд" — туда, куда смотрит камера, но без наклона вверх-вниз.
        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        forward.Normalize();
        Vector3 right = cameraTransform.right;
        right.y = 0;
        right.Normalize();
        moveDirection = forward * input.y + right * input.x;

        isRunning = kb.leftShiftKey.isPressed;
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.25f);

        if (kb.spaceKey.wasPressedThisFrame && isGrounded && CanMove && !IsRolling)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            animator.SetTrigger("Jump");
        }

        if (kb.leftCtrlKey.wasPressedThisFrame && isGrounded && !IsRolling && moveDirection != Vector3.zero)
        {
            IsRolling = true;
            rollEndTime = Time.time + rollTime;
            animator.SetTrigger("Roll");
        }
        if (IsRolling && Time.time > rollEndTime) { IsRolling = false; }

        // Аниматору: 0 — стоим, 0.5 — идём, 1 — бежим.
        float speed = moveDirection.magnitude * (isRunning ? 1f : 0.5f);
        if (!CanMove) { speed = 0; }
        animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime);
        animator.SetBool("Grounded", isGrounded);
    }

    private void FixedUpdate()
    {
        Vector3 velocity;
        if (health != null && health.IsDead)
        {
            velocity = Vector3.zero; // гасим скорость, иначе тело скользит дальше
        }
        else if (IsRolling)
        {
            velocity = transform.forward * rollSpeed;
        }
        else if (CanMove)
        {
            velocity = moveDirection * (isRunning ? runSpeed : walkSpeed) * SpeedBoost;
        }
        else
        {
            velocity = Vector3.zero;
        }

        // Вертикальную скорость (прыжок, падение) оставляем физике.
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // Плавно поворачиваемся лицом туда, куда идём.
        if (moveDirection != Vector3.zero && CanMove && !IsRolling)
        {
            Quaternion look = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, look, turnSpeed * Time.fixedDeltaTime));
        }
    }

    // Повернуться к точке (например, к врагу перед ударом).
    public void FaceTowards(Vector3 point)
    {
        Vector3 dir = point - transform.position;
        dir.y = 0;
        if (dir != Vector3.zero) { transform.rotation = Quaternion.LookRotation(dir); }
    }
}
