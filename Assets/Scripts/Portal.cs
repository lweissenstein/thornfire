using UnityEngine;

public class Portal : MonoBehaviour
{
    void Awake()
    {
        gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.WinGame();
    }
}