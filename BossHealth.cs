using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public int phase2Threshold = 50;  // Phase 2 at 50% health
    
    [Header("UI")]
    public Slider healthSlider;           // World space health bar above boss
    public GameObject screenHealthBar;    // Screen space health bar at top
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    
    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;
    private BossAI bossAI;
    private bool dead = false;
    private bool isPhase2 = false;
    
    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        bossAI = GetComponent<BossAI>();
        
        currentHealth = maxHealth;
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }
    
    void Start()
    {
        UpdateHealthBar();
    }
    
    public void TakeDamage(int damage)
    {
        if (dead) return;
        
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        UpdateHealthBar();
        
        // Play Hurt animation
        if (animator != null)
            animator.SetTrigger("Hurt");
        
        // Play hurt sound
        if (audioSource != null && hurtSound != null)
            audioSource.PlayOneShot(hurtSound);
        
        // Camera shake
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(0.1f, 0.15f);
        
        // Check for Phase 2
        if (!isPhase2 && currentHealth <= phase2Threshold)
        {
            EnterPhase2();
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void EnterPhase2()
    {
        isPhase2 = true;
        
        // Speed up boss
        if (bossAI != null)
            bossAI.chaseSpeed = 5f;
        
        // Change color to red tint
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = new Color(1f, 0.5f, 0.5f);
        
        // Play roar sound
        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);
        
        // Camera shake
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(0.3f, 0.4f);
        
        Debug.Log("BOSS PHASE 2!");
    }
    
    void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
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
        
        // Hide screen health bar
        if (screenHealthBar != null)
            screenHealthBar.SetActive(false);
        
        // Play Death animation
        if (animator != null)
            animator.SetTrigger("Death");
        
        // Play death sound
        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);
        
        // Camera shake
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(0.2f, 0.3f);
        
        // Disable components
        if (bossAI != null) bossAI.enabled = false;
        if (rb != null) rb.velocity = Vector2.zero;
        if (col != null) col.enabled = false;
        
        // Destroy after death animation
        Destroy(gameObject, 1f);
        
        Debug.Log("BOSS DEFEATED!");
    }
    
    public bool IsDead() => dead;
    public bool IsPhase2() => isPhase2;
    public int CurrentHealth => currentHealth;
}