using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 0.9f;
    public LayerMask playerLayer;
    public int attackDamage = 10;
    public float attackCooldown = 1.2f;
    public float attackWindup = 0.12f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip attackSound;

    private Animator animator;
    private EnemyAI enemyAI;
    private Vector3 baseAttackPointLocalPos;
    private float cooldownTimer;
    private bool attacking;

    void Awake()
    {
        animator = GetComponent<Animator>();
        enemyAI = GetComponent<EnemyAI>();

        if (attackPoint != null)
            baseAttackPointLocalPos = attackPoint.localPosition;
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.GameStarted)
            return;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        UpdateAttackPointPosition();

        if (cooldownTimer <= 0f && !attacking && PlayerInRange())
        {
            StartCoroutine(AttackRoutine());
        }
    }

    void UpdateAttackPointPosition()
    {
        if (attackPoint == null || enemyAI == null) return;

        float x = Mathf.Abs(baseAttackPointLocalPos.x);
        attackPoint.localPosition = new Vector3(enemyAI.FacingRight ? x : -x, baseAttackPointLocalPos.y, baseAttackPointLocalPos.z);
    }

    bool PlayerInRange()
    {
        if (attackPoint == null) return false;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.transform.root.CompareTag("Player"))
                return true;
        }

        return false;
    }

    IEnumerator AttackRoutine()
    {
        attacking = true;
        cooldownTimer = attackCooldown;

        if (animator != null)
            animator.SetTrigger("Attack");

        if (audioSource != null && attackSound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(attackSound);
            audioSource.pitch = 1f;
        }

        yield return new WaitForSeconds(attackWindup);

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);

        foreach (Collider2D hit in hits)
        {
            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(attackDamage);
        }

        yield return new WaitForSeconds(0.1f);
        attacking = false;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}