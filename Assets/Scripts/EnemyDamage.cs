using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageCooldown = 1f;
    private float lastDamageTime;

    void OnCollisionStay2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        if (Time.time - lastDamageTime < damageCooldown) return;
        lastDamageTime = Time.time;

        Health health = other.gameObject.GetComponent<Health>();
        if (health == null) health = other.transform.root.GetComponent<Health>();
        if (health != null) health.TakeDamage(damage);
    }
}