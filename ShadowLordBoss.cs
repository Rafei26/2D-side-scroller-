using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShadowLordBoss : MonoBehaviour
{
    [Header("Boss Settings")]
    public int maxHealth = 80;
    public int currentHealth;
    public int phase2Threshold = 40;
    public float phase2Speed = 5f;
    
    [Header("Attack Settings")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float attackRange = 4f;
    
    [Header("Attack Cooldowns")]
    public float slamCooldown = 3f;
    public float dashCooldown = 4f;
    public float fireballCooldown = 2f;
    public float minionCooldown = 8f;
    
    [Header("Summon Settings")]
    public GameObject minionPrefab;
    public int minionsToSummon = 2;
    
    [Header("Visuals")]
    public GameObject bossHealthBarCanvas;
    public Slider bossHealthSlider;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    public AudioClip attackSound;
    
    private bool isPhase2 = false;
    private bool dead = false;
    private BossAI bossAI;
    private Animator animator;
    private Rigidbody2D rb;
    private Transform player;
    private Transform visualChild;
    private SpriteRenderer[] allSprites;
    
    private float slamTimer;
    private float dashTimer;
    private float fireballTimer;
    private float minionTimer;
    private bool isAttacking = false;
    
    void Awake()
    {
        // Find the child that has the visuals and physics
        visualChild = transform.Find("Dark Knight Builtin");
        
        if (visualChild != null)
        {
            // Get components from the child
            rb = visualChild.GetComponent<Rigidbody2D>();
            animator = visualChild.GetComponent<Animator>();
            allSprites = visualChild.GetComponentsInChildren<SpriteRenderer>();
        }
        else
        {
            Debug.LogError("Dark Knight Builtin not found! Make sure it's a child of the boss object.");
        }
        
        // BossAI is on THIS parent object
        bossAI = GetComponent<BossAI>();
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        
        currentHealth = maxHealth;
    }
    
    void Start()
    {
        // Find player
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        
        // Show boss health bar at top of screen
        if (bossHealthBarCanvas != null)
        {
            bossHealthBarCanvas.SetActive(true);
            if (bossHealthSlider != null)
            {
                bossHealthSlider.maxValue = maxHealth;
                bossHealthSlider.value = currentHealth;
            }
        }
        
        // Set timers
        slamTimer = 1f;
        dashTimer = 2f;
        fireballTimer = 1f;
        minionTimer = 3f;
    }
    
    void Update()
    {
        if (dead || player == null) return;
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        // Only attack if player is close enough
        if (distanceToPlayer <= attackRange && !isAttacking)
        {
            UpdateTimers();
            TryAttack();
        }
        
        // Phase transition
        if (!isPhase2 && currentHealth <= phase2Threshold)
        {
            EnterPhase2();
        }
    }
    
    public bool IsDead()
    {
        return dead;
    }
    
    public void TakeDamage(int damage)
    {
        if (dead) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        // Update health bar
        if (bossHealthSlider != null)
            bossHealthSlider.value = currentHealth;
        
        // Play hurt animation on the child
        if (animator != null)
            animator.SetTrigger("Hurt");
        
        // Play hurt sound
        if (audioSource != null && hurtSound != null)
            audioSource.PlayOneShot(hurtSound);
        
        // Camera shake
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(0.1f, 0.15f);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void UpdateTimers()
    {
        slamTimer -= Time.deltaTime;
        dashTimer -= Time.deltaTime;
        fireballTimer -= Time.deltaTime;
        minionTimer -= Time.deltaTime;
    }
    
    void TryAttack()
    {
        // Ground Slam Attack
        if (slamTimer <= 0f)
        {
            StartCoroutine(GroundSlam());
            slamTimer = slamCooldown;
            return;
        }
        
        // Dash Attack
        if (dashTimer <= 0f)
        {
            StartCoroutine(DashAttack());
            dashTimer = dashCooldown;
            return;
        }
        
        // Phase 2 attacks
        if (isPhase2)
        {
            // Fireball Attack
            if (fireballTimer <= 0f)
            {
                StartCoroutine(ShootFireballs());
                fireballTimer = fireballCooldown;
                return;
            }
            
            // Summon Minions
            if (minionTimer <= 0f)
            {
                SummonMinions();
                minionTimer = minionCooldown;
                return;
            }
        }
    }
    
    IEnumerator GroundSlam()
    {
        isAttacking = true;
        if (bossAI != null) bossAI.enabled = false;
        if (rb != null) rb.velocity = Vector2.zero;
        
        // Tell animator on child
        if (animator != null)
            animator.SetTrigger("Attack");
        
        yield return new WaitForSeconds(0.4f);
        
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer < 3f)
            {
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(15);
                    if (CameraShake.Instance != null)
                        CameraShake.Instance.Shake(0.2f, 0.3f);
                }
            }
        }
        
        yield return new WaitForSeconds(0.3f);
        
        if (bossAI != null) bossAI.enabled = true;
        isAttacking = false;
    }
    
    IEnumerator DashAttack()
    {
        isAttacking = true;
        if (bossAI != null) bossAI.enabled = false;
        
        float originalSpeed = bossAI != null ? bossAI.chaseSpeed : 4f;
        if (bossAI != null) bossAI.chaseSpeed = 12f;
        
        float dashDirection = player.position.x > transform.position.x ? 1f : -1f;
        if (rb != null) rb.velocity = new Vector2(dashDirection * 15f, 0);
        
        if (audioSource != null && attackSound != null)
            audioSource.PlayOneShot(attackSound);
        
        yield return new WaitForSeconds(0.3f);
        
        if (rb != null) rb.velocity = Vector2.zero;
        if (bossAI != null) bossAI.chaseSpeed = originalSpeed;
        if (bossAI != null) bossAI.enabled = true;
        isAttacking = false;
    }
    
    IEnumerator ShootFireballs()
    {
        isAttacking = true;
        
        if (firePoint != null && fireballPrefab != null && player != null)
        {
            for (int i = -1; i <= 1; i++)
            {
                Vector2 direction = new Vector2(i * 0.5f, 1f).normalized;
                if (player.position.x < transform.position.x)
                    direction.x = -direction.x;
                
                GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
                Rigidbody2D fbRb = fireball.GetComponent<Rigidbody2D>();
                if (fbRb != null)
                    fbRb.velocity = direction * 8f;
                
                yield return new WaitForSeconds(0.2f);
            }
        }
        
        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }
    
    void SummonMinions()
    {
        for (int i = 0; i < minionsToSummon; i++)
        {
            Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 2f;
            if (minionPrefab != null)
                Instantiate(minionPrefab, spawnPos, Quaternion.identity);
        }
        
        if (audioSource != null && hurtSound != null)
            audioSource.PlayOneShot(hurtSound);
    }
    
    void EnterPhase2()
    {
        isPhase2 = true;
        
        if (bossAI != null)
            bossAI.chaseSpeed = phase2Speed;
        
        // Change color of all sprite parts to red tint
        if (allSprites != null)
        {
            foreach (SpriteRenderer sr in allSprites)
            {
                if (sr != null)
                    sr.color = new Color(1f, 0.5f, 0.5f);
            }
        }
        
        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);
        
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(0.3f, 0.4f);
    }
    
    void Die()
    {
        if (dead) return;
        dead = true;
        
        // Register kills for door
        for (int i = 0; i < 5; i++)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RegisterKill();
        }
        
        // Hide screen-space boss health bar
        if (bossHealthBarCanvas != null)
            bossHealthBarCanvas.SetActive(false);
        
        // Play death animation on child
        if (animator != null)
            animator.SetTrigger("Death");
        
        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);
        
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(0.2f, 0.3f);
        
        if (bossAI != null) bossAI.enabled = false;
        if (rb != null) rb.velocity = Vector2.zero;
        
        Destroy(gameObject, 1f);
        
        Debug.Log("BOSS DEFEATED!");
    }
}