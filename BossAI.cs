using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform leftPoint;
    public Transform rightPoint;
    
    [Header("Movement")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3.5f;
    
    [Header("Detection")]
    public float detectionRange = 7f;
    public float loseRange = 10f;
    public LayerMask playerLayer;
    
    [Header("Ground Check")]
    public Transform groundCheckPoint;
    public float edgeCheckDistance = 0.8f;
    public LayerMask groundLayer;
    
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private BossHealth bossHealth;
    
    private bool movingRight = true;
    private bool chasing;
    private float leftBoundary;
    private float rightBoundary;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossHealth = GetComponent<BossHealth>();
    }
    
    void Start()
    {
        if (leftPoint != null && rightPoint != null)
        {
            leftBoundary = leftPoint.position.x;
            rightBoundary = rightPoint.position.x;
        }
    }
    
    void Update()
    {
        if (bossHealth != null && bossHealth.IsDead()) 
        {
            rb.velocity = Vector2.zero;
            if (animator != null) animator.SetFloat("Speed", 0f);
            return;
        }
        
        if (GameManager.Instance != null && !GameManager.Instance.GameStarted)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            if (animator != null) animator.SetFloat("Speed", 0f);
            return;
        }
        
        DetectPlayer();
        
        if (chasing && player != null)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
        
        // Update animator
        if (animator != null)
            animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        
        // Flip sprite to face movement direction
        if (rb.velocity.x > 0.05f)
        {
            movingRight = true;
            spriteRenderer.flipX = false;
        }
        else if (rb.velocity.x < -0.05f)
        {
            movingRight = false;
            spriteRenderer.flipX = true;
        }
    }
    
    void Patrol()
    {
        if (leftPoint == null || rightPoint == null) return;
        
        float currentX = transform.position.x;
        
        if (movingRight && currentX >= rightBoundary)
            movingRight = false;
        else if (!movingRight && currentX <= leftBoundary)
            movingRight = true;
        
        float dir = movingRight ? 1f : -1f;
        rb.velocity = new Vector2(dir * patrolSpeed, rb.velocity.y);
    }
    
    void ChasePlayer()
    {
        if (player == null) return;
        
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.velocity = new Vector2(dir * chaseSpeed, rb.velocity.y);
    }
    
    void DetectPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (hits.Length > 0)
        {
            player = hits[0].transform;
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
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        if (leftPoint != null && rightPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(leftPoint.position, 0.2f);
            Gizmos.DrawWireSphere(rightPoint.position, 0.2f);
        }
    }
}