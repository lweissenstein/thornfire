using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private float loseAggroRadius = 5f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackDuration = 0.2f;

    [Header("References")]
    [SerializeField] private Transform target;

    private Rigidbody2D rb;
    private Health health;
    private Animator animator;
    private bool isAggro = false;
    private bool isKnockedBack = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();

        if (health != null)
        {
            health.onDeath.AddListener(OnDeath);
        }
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (!isAggro && distance <= detectionRadius)
            isAggro = true;
        else if (isAggro && distance >= loseAggroRadius)
            isAggro = false;
    }

    void FixedUpdate()
    {
        if (isKnockedBack) return;

        if (!isAggro || target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    public void ApplyKnockback(Vector2 direction)
    {
        if (isKnockedBack) return;
        StartCoroutine(KnockbackCoroutine(direction));
    }

    private IEnumerator KnockbackCoroutine(Vector2 direction)
    {
        isKnockedBack = true;
        rb.linearVelocity = direction * knockbackForce;
        yield return new WaitForSeconds(knockbackDuration);
        rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    private void OnDeath()
    {
        isAggro = false;
        rb.linearVelocity = Vector2.zero;
        enabled = false;
        if (animator != null) animator.SetTrigger("dead");
        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseAggroRadius);
    }
}