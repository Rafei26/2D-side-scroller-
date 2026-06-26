using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public Slider healthSlider;
    public float deathDelay = 0.6f;
    public float damageCooldown = 0.2f;

    private int currentHealth;
    private bool dead;
    private bool canTakeDamage = true;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    private Animator animator;
    private Rigidbody2D rb;
    private PlayerController playerController;
    private Collider2D col;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerController = GetComponent<PlayerController>();
        col = GetComponent<Collider2D>();

        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (dead || !canTakeDamage) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        UpdateHealthUI();

        if (currentHealth > 0)
        {
            animator.SetTrigger("Hurt");

            if (audioSource != null && hurtSound != null)
                audioSource.PlayOneShot(hurtSound);

            if (CameraShake.Instance != null)
                CameraShake.Instance.Shake(0.12f, 0.2f);

            StartCoroutine(DamageCooldownRoutine());
        }
        else
        {
            StartCoroutine(DieRoutine());
        }
    }

    public void Heal(int amount)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateHealthUI();
    }

    IEnumerator DamageCooldownRoutine()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canTakeDamage = true;
    }

    IEnumerator DieRoutine()
    {
        dead = true;

        rb.velocity = Vector2.zero;
        if (playerController != null)
            playerController.enabled = false;

        animator.SetTrigger("Death");

        if (audioSource != null && deathSound != null)
            audioSource.PlayOneShot(deathSound);

        yield return new WaitForSecondsRealtime(deathDelay);

        if (GameManager.Instance != null)
            GameManager.Instance.LoseGame();
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (UIManager.Instance != null)
            UIManager.Instance.UpdatePlayerHealth(currentHealth, maxHealth);
    }

    public int CurrentHealth => currentHealth;
}