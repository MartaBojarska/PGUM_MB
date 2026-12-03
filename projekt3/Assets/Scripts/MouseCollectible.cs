using UnityEngine;

public class MouseCollectible : MonoBehaviour
{
    public float speed = 2f;
    public float changeDirTime = 2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Vector2 moveDir;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        PickNewDirection();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            PickNewDirection();
        }

        if (GameManager.Instance != null)
        {
            Vector2 pos = transform.position;
            if (pos.x < GameManager.Instance.mapMin.x) moveDir.x = Mathf.Abs(moveDir.x);
            else if (pos.x > GameManager.Instance.mapMax.x) moveDir.x = -Mathf.Abs(moveDir.x);

            if (pos.y < GameManager.Instance.mapMin.y) moveDir.y = Mathf.Abs(moveDir.y);
            else if (pos.y > GameManager.Instance.mapMax.y) moveDir.y = -Mathf.Abs(moveDir.y);
        }

        if (sr != null)
        {
            if (moveDir.x < -0.05f) sr.flipX = true;
            else if (moveDir.x > 0.05f) sr.flipX = false;
        }

        if (anim != null)
        {
            anim.SetBool("IsMoving", moveDir.magnitude > 0.05f);
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveDir * speed;
        }
    }

    void PickNewDirection()
    {
        if (Random.value < 0.3f)
        {
            moveDir = Vector2.zero;
        }
        else
        {
            moveDir = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        }
        timer = Random.Range(1.5f, changeDirTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectMouse();
            }
            Destroy(gameObject);
        }
    }
}