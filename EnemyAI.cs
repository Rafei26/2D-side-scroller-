using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Points (LOCAL)")]
    public Transform leftPoint;
    public Transform rightPoint;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    [Header("Detection")]
    public float detectionRange = 5f;
    public float loseRange = 7f;
    public LayerMask playerLayer;

    [Header("Ground Check")]
    public Transform groundCheckPoint;
    public float edgeCheckDistance = 0.8f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private EnemyHealth enemyHealth;
    private Transform player;

    private bool movingRight = true;
    private bool chasing;

    private float leftBoundary;
    private float rightBoundary;

    public bool FacingRight { get; private set; } = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void Start()
    {
        float startX = transform.position.x;

        float leftOffset = leftPoint.localPosition.x;
        float rightOffset = rightPoint.localPosition.x;

        leftBoundary = startX + Mathf.Min(leftOffset, rightOffset);
        rightBoundary = startX + Mathf.Max(leftOffset, rightOffset);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.GameStarted)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animator.SetFloat("Speed", 0f);
            return;
        }

        DetectPlayer();

        if (chasing && player != null)
        {
            if (enemyHealth != null) enemyHealth.SetAlerted(true);
            ChasePlayer();
        }
        else
        {
            if (enemyHealth != null) enemyHealth.SetAlerted(false);
            Patrol();
        }

        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));

        if (rb.velocity.x > 0.05f)
        {
            FacingRight = true;
            spriteRenderer.flipX = false;
        }
        else if (rb.velocity.x < -0.05f)
        {
            FacingRight = false;
            spriteRenderer.flipX = true;
        }
    }

    void Patrol()
    {
        float currentX = transform.position.x;

        if (movingRight && currentX >= rightBoundary)
            movingRight = false;
        else if (!movingRight && currentX <= leftBoundary)
            movingRight = true;

        if (IsAtEdge())
            movingRight = !movingRight;

        float dir = movingRight ? 1f : -1f;
        rb.velocity = new Vector2(dir * patrolSpeed, rb.velocity.y);
    }

    void ChasePlayer()
    {
        if (player == null) return;

        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.velocity = new Vector2(dir * chaseSpeed, rb.velocity.y);

        if (dir > 0f) movingRight = true;
        else if (dir < 0f) movingRight = false;
    }

    void DetectPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform.root;
            chasing = true;
        }
        else
        {
            if (player != null)
            {
                float distance = Vector2.Distance(transform.position, player.position);
                if (distance > loseRange)
                {
                    player = null;
                    chasing = false;
                }
            }
            else
            {
                chasing = false;
            }
        }
    }

    bool IsAtEdge()
    {
        if (groundCheckPoint == null) return false;

        Vector2 origin = groundCheckPoint.position;
        Vector2 direction = movingRight ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(origin + direction * 0.3f, Vector2.down, edgeCheckDistance, groundLayer);
        return hit.collider == null;
    }
}