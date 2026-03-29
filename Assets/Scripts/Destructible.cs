using UnityEngine;

public class Destructible : MonoBehaviour
{
    void Awake()
    {
        Health health = GetComponent<Health>();
        if (health != null)
            health.onDeath.AddListener(OnDeath);
    }

    private void OnDeath()
    {
        Destroy(gameObject);
    }
}