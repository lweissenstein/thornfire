using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float invincibilityDuration = 1f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private BoxCollider2D attackHitbox;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 lastDirection = Vector2.down;
    private PlayerInputActions inputActions;
    private bool isAttacking = false;
    private int lastAttackIndex = 2;
    private bool isInvincible = false;
    private Health health;
    private bool isMovementLocked = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();
        inputActions.Player.Attack.performed += OnAttack;
        attackHitbox.enabled = false;

        if (health != null)
        {
            health.onHit.AddListener(OnHit);
            health.onDeath.AddListener(OnDeath);
        }
    }

    void Start()
    {
        if (health != null && HUDManager.Instance != null)
            HUDManager.Instance.UpdateHearts(health.GetCurrentHealth());
    }

    void Update()
    {
        if (isMovementLocked)
        {
            moveInput = Vector2.zero;
            animator.SetBool("moving", false);
            return;
        }

        moveInput = inputActions.Player.Move.ReadValue<Vector2>().normalized;

        if (moveInput != Vector2.zero)
            lastDirection = moveInput;

        animator.SetFloat("x", lastDirection.x);
        animator.SetFloat("y", lastDirection.y);
        animator.SetBool("moving", moveInput != Vector2.zero);

        attackHitbox.offset = lastDirection * 0.5f;
    }

    void FixedUpdate()
    {
        if (isMovementLocked)
        {
            moveInput = Vector2.zero;
            animator.SetBool("moving", false);
            return;
        }

        rb.linearVelocity = moveInput * (isAttacking ? moveSpeed * 0.1f : moveSpeed);
    }

    private void OnAttack(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (isAttacking) return;

        lastAttackIndex = lastAttackIndex == 1 ? 2 : 1;
        animator.SetInteger("attackIndex", lastAttackIndex);
        animator.SetTrigger("attack");
        isAttacking = true;
        StartCoroutine(AttackCooldown());
    }

    private IEnumerator AttackCooldown()
    {
        yield return null;

        AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);
        float clipLength = clips.Length > 0 ? clips[0].clip.length : 0.5f;

        yield return new WaitForSeconds(clipLength * 0.05f);
        attackHitbox.enabled = true;

        yield return new WaitForSeconds(clipLength * 0.3f);
        attackHitbox.enabled = false;

        yield return new WaitForSeconds(clipLength * 0.3f);
        isAttacking = false;
    }

    private void OnHit()
    {
        if (isInvincible) return;
        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateHearts(health.GetCurrentHealth());
        StartCoroutine(InvincibilityFrames());
    }

    private IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    public void SetMovementLocked(bool locked)
    {
        isMovementLocked = locked;
    }

    private void OnDeath()
    {
        GameManager.Instance.GameOver();
    }

    void OnDestroy()
    {
        if (inputActions != null)
        {
            inputActions.Player.Attack.performed -= OnAttack;
            inputActions.Player.Disable();
        }
    }
}