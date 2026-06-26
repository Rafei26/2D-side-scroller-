
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Attack")]
    public Transform attackPoint;
    public float attackRange = 1f;
    public LayerMask enemyLayer;
    public int attackDamage = 10;
    public int powerAttackDamage = 25;
    public float attackHitDelay = 0.12f;
    public float attackRecoverDelay = 0.22f;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip attackSound;
    public AudioClip powerAttackSound;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector3 attackPointBaseLocalPos;

    private float moveInput;
    private bool isGrounded;
    private bool isRunning;
    private bool isDead;
    private bool isAttacking;
    private bool isClimbing;
    private bool facingRight = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (attackPoint != null)
            attackPointBaseLocalPos = attackPoint.localPosition;
    }

    void Update()
    {
        if (isDead) return;

        if (GameManager.Instance != null && !GameManager.Instance.GameStarted)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            UpdateAnimator(0f);
            return;
        }

        CheckGround();
        HandleInput();
        UpdateAttackPointPosition();
        UpdateAnimator(Mathf.Abs(rb.velocity.x));
    }

    void FixedUpdate()
    {
        if (isDead || isAttacking) return;
        Move();
    }

    void HandleInput()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (moveInput > 0)
            facingRight = true;
        else if (moveInput < 0)
            facingRight = false;

        spriteRenderer.flipX = !facingRight;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isClimbing)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            animator.SetTrigger("Jump");

            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

        if ((Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0)) && !isAttacking)
        {
            StartCoroutine(DoAttack(false));
        }

        if (Input.GetKeyDown(KeyCode.Q) && !isAttacking)
        {
            StartCoroutine(DoAttack(true));
        }
    }

    void Move()
    {
        float speed = isRunning ? runSpeed : moveSpeed;

        if (isClimbing)
        {
            float vertical = Input.GetAxisRaw("Vertical");
            rb.velocity = new Vector2(0f, vertical * runSpeed * 0.6f);
        }
        else
        {
            rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
        }
    }

    void CheckGround()
    {
        if (groundCheck == null) return;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void UpdateAnimator(float horizontalSpeed)
    {
        animator.SetFloat("Speed", horizontalSpeed);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.velocity.y);
        animator.SetBool("Climb", isClimbing);
    }

    void UpdateAttackPointPosition()
    {
        if (attackPoint == null) return;

        float x = Mathf.Abs(attackPointBaseLocalPos.x);
        attackPoint.localPosition = new Vector3(facingRight ? x : -x, attackPointBaseLocalPos.y, attackPointBaseLocalPos.z);
    }


    IEnumerator DoAttack(bool power)
    {
        isAttacking = true;
        rb.velocity = new Vector2(0f, rb.velocity.y);

        if (power)
        {
            animator.SetTrigger("PowerAttack");
            if (audioSource != null && powerAttackSound != null)
                audioSource.PlayOneShot(powerAttackSound);
        }
        else
        {
            animator.SetTrigger("Attack");
            if (audioSource != null && attackSound != null)
                audioSource.PlayOneShot(attackSound);
        }
        
        yield return new WaitForSeconds(attackHitDelay);

        if (attackPoint != null)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

            foreach (Collider2D enemy in hits)
            {
                // Check for regular enemy health
                EnemyHealth enemyHealth = enemy.GetComponentInParent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    if (power)
                        enemyHealth.TakeDamage(powerAttackDamage);
                    else
                        enemyHealth.TakeDamage(attackDamage);
                    
                    if (CameraShake.Instance != null)
                        CameraShake.Instance.Shake(0.1f, 0.15f);
                    continue;
                }
                
                // Check for boss health
                BossHealth bossHealth = enemy.GetComponentInParent<BossHealth>();
                if (bossHealth != null)
                {
                    if (power)
                        bossHealth.TakeDamage(powerAttackDamage);
                    else
                        bossHealth.TakeDamage(attackDamage);
                    
                    if (CameraShake.Instance != null)
                        CameraShake.Instance.Shake(0.1f, 0.15f);
                }
            }
        }

        yield return new WaitForSeconds(attackRecoverDelay);
        isAttacking = false;
    }

    public void SetClimbing(bool climbing)
    {
        isClimbing = climbing;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}