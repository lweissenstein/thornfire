using UnityEngine;

public class InteractableTree : MonoBehaviour
{
    private Animator animator;
    private bool hasBeenInteracted = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void TriggerInteract()
    {
        if (hasBeenInteracted) return;
        hasBeenInteracted = true;
        animator.SetTrigger("interact");
        GameManager.Instance.AddFlower();
    }
}