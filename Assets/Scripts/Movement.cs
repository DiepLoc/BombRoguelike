using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Stats))]
public class Movement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private bool isFlipLeftLock = false;

    [Header("Dash")]
    [SerializeField] private float dashSpeed;
    [SerializeField] private float dashTime;
    [SerializeField] private float dashCd;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 lastDirection;
    private Vector2 direction;
    private bool isDashing;
    private bool inDashCd = false;
    public bool Dashable => dashSpeed > 0 && !isDashing && !inDashCd;
    private Knockback kb;
    private Stats stats;
    private Health health;


    public Vector2 LastDirection => lastDirection;

    private float finalDashSpeed => dashSpeed + stats.DashSpeed * 5;

    private float finalDashTime => dashSpeed / finalDashSpeed * dashTime;
    private float finalSpeed => speed * (1 + stats.Speed * 0.25f);

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        kb = GetComponent<Knockback>();
        stats = GetComponent<Stats>();
        health = GetComponent<Health>();
    }

    public void Init(float baseSpeed, float vDashSpeed, float vDashTime, float vDashCd)
    {
        speed = baseSpeed;
        dashCd = vDashCd;
        dashSpeed = vDashSpeed;
        dashTime = vDashTime;
    }

    private void OnEnable()
    {
        inDashCd = false;
        isDashing = false;
    }



    void Update()
    {
        if (!health.IsAlive)
        {
            direction = Vector2.zero;
        }


        // animation update
        animator.speed = finalSpeed / speed;
        animator.SetFloat("VeloX", direction.x);
        animator.SetFloat("VeloY", direction.y);
        animator.SetFloat("LastVeloX", lastDirection.x);
        animator.SetFloat("LastVeloY", lastDirection.y);
        animator.SetFloat("Speed", direction.sqrMagnitude);
        animator.SetBool("IsDashing", isDashing);
        animator.SetBool("IsDying", health.LifeState == Health.LifeStates.Dying);

        if (!isFlipLeftLock && lastDirection.x != 0)
        {
            spriteRenderer.flipX = lastDirection.x < 0;
        }
    }

    private void FixedUpdate()
    {
        kb.UpdateKnockback(Time.fixedDeltaTime);

        if (!isDashing)
        {
            //transform.position = transform.position + new Vector3(moveInput.x, moveInput.y, 0) * speed * Time.fixedDeltaTime;
            rb.linearVelocity = direction.normalized * finalSpeed + kb.KnockbackVelocity;
        }
    }

    public void OnMove(Vector2 dir)
    {
        if (!health.IsAlive) return;

        direction = dir.normalized;
        if (direction.sqrMagnitude > 0.01f)
        {
            lastDirection = direction;
        }
    }

    public void OnDash(Vector2 dir)
    {
        if (dir == Vector2.zero) return;
        OnMove(dir);
        OnDash();
    }

    public void OnDash()
    {
        if (!health.IsAlive) return;

        if (Dashable && lastDirection.sqrMagnitude > 0.01f)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        rb.linearVelocity = lastDirection.normalized * finalDashSpeed;
        isDashing = true;
        inDashCd = true;
        EventManager.RaiseDash(this);
        yield return new WaitForSeconds(finalDashTime);

        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        yield return new WaitForSeconds(dashCd);
        inDashCd = false;
    }
}
