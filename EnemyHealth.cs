using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 30;
    public Slider healthSlider;
    public GameObject healthBarRoot;
    public float hideDelay = 1.5f;
    public float deathDelay = 0.6f;

    private int currentHealth;
    private bool dead;
    private bool alerted;
    private float hideTimer;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;
    private EnemyAI enemyAI;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        enemyAI = GetComponent<EnemyAI>();

        currentHealth = maxHealth;
    }

    void Start()
    {
        UpdateHealthBar();

        if (healthBarRoot != null)
            healthBarRoot.SetActive(false);
    }

    void Update()
    {
        if (dead) return;

        if (healthBarRoot != null && healthBarRoot.activeSelf && !alerted)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f)
                healthBarRoot.SetActive(false);
        }
    }

    public void SetAlerted(bool value)
    {
        alerted = value;

        if (value)
            ShowHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        UpdateHealthBar();
        ShowHealthBar();

        if (animator != null)
            animator.SetTrigger("Hurt");

            if (audioSource != null && hurtSound != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(hurtSound);
                audioSource.pitch = 1f;
            }

        if (currentHealth <= 0)
            StartCoroutine(DieRoutine());
    }

    void ShowHealthBar()
    {
        if (healthBarRoot != null)
            healthBarRoot.SetActive(true);

        hideTimer = hideDelay;
    }

    IEnumerator DieRoutine()
    {
        if (dead) yield break;
        dead = true;

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterKill();

        if (enemyAI != null)
            enemyAI.enabled = false;

        if (rb != null)
            rb.velocity = Vector2.zero;

        if (col != null)
            col.enabled = false;

        if (animator != null)
            animator.SetTrigger("Death");

            if (audioSource != null && deathSound != null)
                audioSource.PlayOneShot(deathSound);

        yield return new WaitForSecondsRealtime(deathDelay);

        Destroy(gameObject);
    }

    void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public int CurrentHealth => currentHealth;
}