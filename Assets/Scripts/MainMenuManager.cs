using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject firstSelected;

    void Start()
    {
        Time.timeScale = 1f;
        if (firstSelected != null)
            EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}