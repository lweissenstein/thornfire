using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [SerializeField] private TextMeshProUGUI flowerText;
    [SerializeField] private TextMeshProUGUI heartText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateFlowers(int count)
    {
        flowerText.text = "x " + count;
    }

    public void UpdateHearts(int count)
    {
        heartText.text = "x " + count;
    }
}