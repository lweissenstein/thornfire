using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        Health health = other.GetComponent<Health>();
        if (health == null)
            health = other.transform.root.GetComponent<Health>();
        if (health != null)
            health.TakeDamage(damage);

        EnemyController enemy = other.transform.root.GetComponent<EnemyController>();
        if (enemy != null)
        {
            Vector2 knockbackDir = ((Vector2)other.transform.position - (Vector2)transform.root.position).normalized;
            enemy.ApplyKnockback(knockbackDir);
        }

        InteractableTree tree = other.transform.root.GetComponent<InteractableTree>();
        if (tree != null)
            tree.TriggerInteract();
    }
}