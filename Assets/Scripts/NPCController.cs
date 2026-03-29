using UnityEngine;
using UnityEngine.InputSystem;

public class NPCController : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private string npcName = "???";
    [TextArea(3, 6)]
    [SerializeField] private string[] dialogueLines;

    [SerializeField] private PlayerController playerController;

    private bool playerInRange = false;
    private bool isOpen = false;
    private int currentLine = 0;
    private PlayerInputActions inputActions;

    void Awake()
    {
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();
        inputActions.Player.Interact.performed += _ => { if (playerInRange) Advance(); };
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        Close();
    }

    private void Advance()
    {
        if (!isOpen)
        {
            isOpen = true;
            currentLine = 0;
            DialogueUI.Instance.ShowLine(npcName, dialogueLines[currentLine]);
            if (playerController != null) playerController.SetMovementLocked(true);
            return;
        }

        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            Close();
            return;
        }

        DialogueUI.Instance.ShowLine(npcName, dialogueLines[currentLine]);
    }

    private void Close()
    {
        isOpen = false;
        currentLine = 0;
        DialogueUI.Instance.Hide();
        if (playerController != null) playerController.SetMovementLocked(false);
    }

    void OnDestroy()
    {
        if (inputActions != null)
            inputActions.Player.Disable();
    }
}