using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float castInterval = 2f;
    [SerializeField] private float castIntervalVariance = 2f;
    [SerializeField] private float castDuration = 1.5f;
    [SerializeField] private float castDamageRadius = 2f;
    [SerializeField] private int castDamage = 1;

    [Header("Detection")]
    [SerializeField] private float detectionRadius = 6f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform target;
    [SerializeField] private CastEffect castEffect;

    private Rigidbody2D rb;
    private Health health;
    private bool isDead = false;
    private bool isCasting = false;
    private bool isAggro = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        if (health != null)
            health.onDeath.AddListener(OnDeath);
    }

    void Update()
    {
        if (isDead || target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (!isAggro && distance <= detectionRadius)
        {
            isAggro = true;
            StartCoroutine(BossLoop());
        }
    }

    void FixedUpdate()
    {
        if (isDead || isCasting || !isAggro || target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
        animator.SetBool("moving", true);
    }

    private IEnumerator BossLoop()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(castInterval + Random.Range(0f, castIntervalVariance));
            if (isDead) yield break;

            isCasting = true;
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("moving", false);
            animator.SetTrigger("casting");

            yield return new WaitForSeconds(castDuration * 0.4f);
            if (castEffect != null) castEffect.Play(castDamageRadius);

            yield return new WaitForSeconds(castDuration * 0.1f);
            PerformCastDamage();

            yield return new WaitForSeconds(castDuration * 0.5f);
            isCasting = false;
        }
    }

    private void PerformCastDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, castDamageRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Health h = hit.GetComponent<Health>();
                if (h == null) h = hit.transform.root.GetComponent<Health>();
                if (h != null) h.TakeDamage(castDamage);
            }
        }
    }

    private void OnDeath()
    {
        isDead = true;
        isCasting = false;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("dead");
        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(2f);
        GameManager.Instance.BossDefeated();
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, castDamageRadius);
    }
}