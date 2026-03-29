using UnityEngine;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void ShowLine(string speakerName, string line)
    {
        panel.SetActive(true);
        nameText.text = speakerName;
        dialogueText.text = line;
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}
