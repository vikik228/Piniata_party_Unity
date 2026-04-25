using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [Header("Настройки UI")]
    public GameObject pauseMenuPanel; // Панель PauseMenu из иерархии
    
    private bool isPaused = false;

    void Start()
    {
        // Гарантируем, что игра начинается в рабочем режиме
        Resume();
    }

    void Update()
    {
        // Проверка нажатия ESC через новую систему ввода
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true); // Включаем панель
        Time.timeScale = 0f; // Останавливаем время

        // 1. Управление курсором
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 2. ОЧЕНЬ ВАЖНО для Input System: 
        // Сбрасываем фокус, чтобы кнопки начали ловить мышь
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void Resume()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false); // Прячем панель
        Time.timeScale = 1f; // Запускаем время

        // Возвращаем курсор в игровой режим
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Restart()
    {
        // Перед перезагрузкой ВСЕГДА возвращаем время в 1
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        // Убедись, что сцена с таким именем добавлена в Build Settings
        SceneManager.LoadScene("MainMenu");
    }
}