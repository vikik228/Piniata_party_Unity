using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using TMPro;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("Настройки сцен")]
    public string firstLevelName = "Level1";

    [Header("Главные элементы интерфейса")]
    public GameObject mainButtonsContainer;

    [Header("Панели вкладок")]
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public GameObject codesPanel;

    [Header("Настройки звука")]
    public AudioMixer mainMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Система кодов")]
    public TMP_InputField codeInput;
    public TMP_Text statusText;
    public float statusDisplayTime = 3f; // Время отображения надписи
    
    [Header("Настройки анимации")]
    public float fadeSpeed = 0.3f; // Скорость плавного перехода

    public static bool isGodMode = false;
    private Coroutine statusCoroutine;

    private void Start()
    {
        // Мгновенно выключаем всё лишнее при старте
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        codesPanel.SetActive(false);
        mainButtonsContainer.SetActive(true);
        
        if (statusText != null) statusText.text = "";
    }

    // --- ЛОГИКА КНОПОК ---
    public void PlayGame() => SceneManager.LoadScene(firstLevelName);
    public void QuitGame() => Application.Quit();

    // --- ПЛАВНЫЕ ПЕРЕХОДЫ ---
    public void OpenSettings() => StartCoroutine(FadeSequence(settingsPanel));
    public void OpenCredits() => StartCoroutine(FadeSequence(creditsPanel));
    public void OpenCodes() => StartCoroutine(FadeSequence(codesPanel));
    public void CloseAll() => StartCoroutine(BackToMenu());

    IEnumerator FadeSequence(GameObject panel)
    {
        // Скрываем главные кнопки
        yield return StartCoroutine(FadeCanvas(mainButtonsContainer, 1, 0, false));
        
        // Включаем и проявляем панель
        panel.SetActive(true);
        yield return StartCoroutine(FadeCanvas(panel, 0, 1, true));
    }

    IEnumerator BackToMenu()
    {
        // Находим, какая панель сейчас открыта
        GameObject activePanel = null;
        if (settingsPanel.activeSelf) activePanel = settingsPanel;
        else if (creditsPanel.activeSelf) activePanel = creditsPanel;
        else if (codesPanel.activeSelf) activePanel = codesPanel;

        if (activePanel != null)
            yield return StartCoroutine(FadeCanvas(activePanel, 1, 0, false));
        
        // Возвращаем главные кнопки
        mainButtonsContainer.SetActive(true);
        yield return StartCoroutine(FadeCanvas(mainButtonsContainer, 0, 1, true));
    }

    IEnumerator FadeCanvas(GameObject obj, float start, float end, bool isOpening)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();

        float time = 0;
        while (time < fadeSpeed)
        {
            time += Time.deltaTime;
            float progress = time / fadeSpeed;
            cg.alpha = Mathf.Lerp(start, end, progress);
            
            // Эффект легкого масштабирования
            float scale = Mathf.Lerp(isOpening ? 0.95f : 1f, isOpening ? 1f : 0.95f, progress);
            obj.transform.localScale = Vector3.one * scale;
            
            yield return null;
        }

        cg.alpha = end;
        if (end == 0) obj.SetActive(false);
    }

    // --- НАСТРОЙКИ ЗВУКА ---
    public void SetMusicVolume(float volume) => mainMixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Max(0.0001f, volume)) * 20);
    public void SetSFXVolume(float volume) => mainMixer.SetFloat("SFXVol", Mathf.Log10(Mathf.Max(0.0001f, volume)) * 20);

    // --- СИСТЕМА КОДОВ ---
    public void CheckCode()
    {
        string enteredCode = codeInput.text.ToLower().Trim();

        if (enteredCode == "god")
        {
            isGodMode = !isGodMode;
            ShowStatus(isGodMode ? "GOD MODE: <color=green>ON</color>" : "GOD MODE: <color=red>OFF</color>");
        }
        else
        {
            ShowStatus("<color=red>INVALID CODE</color>");
        }

        codeInput.text = "";
    }

    private void ShowStatus(string message)
    {
        if (statusCoroutine != null) StopCoroutine(statusCoroutine);
        statusCoroutine = StartCoroutine(StatusDisplayRoutine(message));
    }

    IEnumerator StatusDisplayRoutine(string message)
    {
        statusText.text = message;
        yield return new WaitForSeconds(statusDisplayTime);
        statusText.text = "";
    }
}