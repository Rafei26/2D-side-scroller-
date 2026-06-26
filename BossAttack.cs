using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackPoint;
    public float attackRange = 1.2f;
    public LayerMask playerLayer;
    public int attackDamage = 15;
    public float attackCooldown = 1.5f;
    public float attackWindup = 0.2f;
    
    [Header("Power Attack Settings")]
    public int powerAttackDamage = 25;
    public float powerAttackCooldown = 4f;
    public float powerAttackWindup = 0.5f;
    
    [Header("Fireball Settings")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float fireballCooldown = 3f;
    
    [Header("Minion Settings")]
    public GameObject minionPrefab;     // Drag your regular enemy prefab here
    public int minionsToSpawn = 2;
    public float minionCooldown = 10f;  // Spawn minions every 10 seconds in Phase 2
    public float minionSpawnDelay = 0.5f; // Delay between each minion spawn
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip attackSound;
    public AudioClip powerAttackSound;
    
    private Animator animator;
    private BossHealth bossHealth;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseAttackPointLocalPos;
    private float attackTimer;
    private float powerAttackTimer;
    private float fireballTimer;
    private float minionTimer;
    private bool isAttacking;
    private bool facingRight = true;
    
    void Awake()
    {
        animator = GetComponent<Animator>();
        bossHealth = GetComponent<BossHealth>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (attackPoint != null)
            baseAttackPointLocalPos = attackPoint.localPosition;
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }
    
    void Update()
    {
        if (bossHealth != null && bossHealth.IsDead()) return;
        
        if (GameManager.Instance != null && !GameManager.Instance.GameStarted)
            return;
        
        // Update facing direction
        facingRight = !spriteRenderer.flipX;
        
        // Update timers
        attackTimer -= Time.deltaTime;
        powerAttackTimer -= Time.deltaTime;
        fireballTimer -= Time.deltaTime;
        minionTimer -= Time.deltaTime;
        
        UpdateAttackPointPosition();
        
        if (isAttacking) return;
        
        bool playerInRange = PlayerInRange();
        
        // PHASE 2 ATTACKS
        if (bossHealth != null && bossHealth.IsPhase2())
        {
            // Spawn Minions
            if (minionTimer <= 0f && minionPrefab != null)
            {
                StartCoroutine(SpawnMinionsRoutine());
                minionTimer = minionCooldown;
                return;
            }
            
            // Fireball Attack
            if (fireballTimer <= 0f && fireballPrefab != null)
            {
                StartCoroutine(FireballRoutine());
                fireballTimer = fireballCooldown;
                return;
            }
            
            // Power Attack (close range)
            if (powerAttackTimer <= 0f && playerInRange)
            {
                StartCoroutine(PowerAttackRoutine());
                powerAttackTimer = powerAttackCooldown;
                return;
            }
        }
        
        // Normal Attack (always available)
        if (attackTimer <= 0f && playerInRange)
        {
            StartCoroutine(AttackRoutine());
            attackTimer = attackCooldown;
        }
    }
    
    void UpdateAttackPointPosition()
    {
        if (attackPoint == null) return;
        
        float x = Mathf.Abs(baseAttackPointLocalPos.x);
        attackPoint.localPosition = new Vector3(facingRight ? x : -x, baseAttackPointLocalPos.y, baseAttackPointLocalPos.z);
    }
    
    bool PlayerInRange()
    {
        if (attackPoint == null) return false;
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);
        
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
                return true;
        }
        return false;
    }
    
    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        
        if (animator != null)
            animator.SetTrigger("Attack");
        
        if (audioSource != null && attackSound != null)
            audioSource.PlayOneShot(attackSound);
        
        yield return new WaitForSeconds(attackWindup);
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);
        
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                    playerHealth.TakeDamage(attackDamage);
            }
        }
        
        yield return new WaitForSeconds(0.2f);
        isAttacking = false;
    }
    
    IEnumerator PowerAttackRoutine()
    {
        isAttacking = true;
        
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
        
        if (animator != null)
            animator.SetTrigger("PowerAttack");
        
        if (audioSource != null && powerAttackSound != null)
            audioSource.PlayOneShot(powerAttackSound);
        
        yield return new WaitForSeconds(powerAttackWindup);
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange * 1.5f, playerLayer);
        
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(powerAttackDamage);
                    if (CameraShake.Instance != null)
                        CameraShake.Instance.Shake(0.2f, 0.3f);
                }
            }
        }
        
        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }
    
    IEnumerator FireballRoutine()
    {
        isAttacking = true;
        
        if (animator != null)
            animator.SetTrigger("PowerAttack");
        
        yield return new WaitForSeconds(0.3f);
        
        if (fireballPrefab != null && firePoint != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Vector2 direction = (player.transform.position - firePoint.position).normalized;
                GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
                Rigidbody2D rb = fireball.GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.velocity = direction * 8f;
            }
        }
        
        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }
    
    IEnumerator SpawnMinionsRoutine()
    {
        isAttacking = true;
        
        Debug.Log($"BOSS: Spawning {minionsToSpawn} minions!");
        
        // Play spawn sound
        if (audioSource != null && attackSound != null)
            audioSource.PlayOneShot(attackSound);
        
        for (int i = 0; i < minionsToSpawn; i++)
        {
            // Calculate spawn position (left and right of boss)
            float spawnX = transform.position.x + (i % 2 == 0 ? -2f : 2f);
            Vector2 spawnPos = new Vector2(spawnX, transform.position.y);
            
            // Spawn minion
            if (minionPrefab != null)
            {
                GameObject minion = Instantiate(minionPrefab, spawnPos, Quaternion.identity);
                Debug.Log($"Minion {i+1} spawned at {spawnPos}");
            }
            
            yield return new WaitForSeconds(minionSpawnDelay);
        }
        
        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }
    
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}