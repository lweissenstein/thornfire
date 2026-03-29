using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject portal;
    [SerializeField] private CanvasGroup fadeCanvas;

    public int flowersCollected = 0;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void AddFlower()
    {
        flowersCollected++;
        HUDManager.Instance.UpdateFlowers(flowersCollected);
    }

    public void BossDefeated()
    {
        Debug.Log("Portal slot: " + (portal != null ? portal.name : "NULL"));
        if (portal != null)
            portal.SetActive(true);
    }


    public void WinGame()
    {
        StartCoroutine(FadeAndLoad("MainMenu"));
    }

    public void GameOver()
    {
        StartCoroutine(FadeAndLoad("MainMenu"));
    }

    private IEnumerator FadeAndLoad(string scene)
    {
        float duration = 1.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (fadeCanvas != null)
                fadeCanvas.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        SceneManager.LoadScene(scene);
    }
}