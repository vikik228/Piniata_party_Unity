using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VictoryMenu : MonoBehaviour
{
    [Header("Настройки UI")]
    public GameObject victoryScreen; 
    public Button firstSelectedButton; // Сюда перетащи кнопку NextLevelButton

    public void ShowVictory()
    {
        victoryScreen.SetActive(true);
        Time.timeScale = 0f;

        // Прячем курсор совсем, чтобы не мешал
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Даем фокус кнопке, чтобы Enter и W/S заработали сразу
        if (EventSystem.current != null && firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            firstSelectedButton.Select();
        }
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}