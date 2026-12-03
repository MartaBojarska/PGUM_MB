using UnityEngine;

public class CatController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Joystick joystick;

    [Header("Losowe animacje w bezruchu")]
    public float minIdleWait = 3f;
    public float maxIdleWait = 6f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Vector2 moveInput;
    private float idleTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        ResetIdleTimer();
    }

    void Update()
    {
        float x = joystick != null ? joystick.Horizontal : 0f;
        float y = joystick != null ? joystick.Vertical : 0f;

        if (x == 0 && y == 0)
        {
            x = Input.GetAxisRaw("Horizontal");
            y = Input.GetAxisRaw("Vertical");
        }

        moveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        float speedMagnitude = moveInput.magnitude;

        if (moveInput.x < -0.05f) spriteRenderer.flipX = true;
        else if (moveInput.x > 0.05f) spriteRenderer.flipX = false;

        if (animator != null)
        {
            animator.SetFloat("Speed", speedMagnitude);
        }

        if (speedMagnitude < 0.05f)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                PlayRandomIdleAction();
                ResetIdleTimer();
            }
        }
        else
        {
            ResetIdleTimer();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void PlayRandomIdleAction()
    {
        if (animator == null) return;

        int rand = Random.Range(0, 3);
        if (rand == 0) animator.SetTrigger("Itch");
        else if (rand == 1) animator.SetTrigger("Lay");
        else animator.SetTrigger("Lick");
    }

    void ResetIdleTimer()
    {
        idleTimer = Random.Range(minIdleWait, maxIdleWait);
    }
}