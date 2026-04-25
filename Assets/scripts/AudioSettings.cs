using UnityEngine;
using UnityEngine.Audio; // Обязательно для работы с миксером
using UnityEngine.UI;    // Обязательно для работы со слайдерами

public class AudioSettings : MonoBehaviour
{
    [Header("Ссылки")]
    public AudioMixer mainMixer; // Сюда перетащишь MainMixer
    public Slider musicSlider;   // Сюда слайдер музыки
    public Slider sfxSlider;     // Сюда слайдер звуков

    void Start()
    {
        // Загружаем настройки, которые игрок выставил раньше
        // Если их нет, ставим громкость на 0.75 (75%)
        float savedMusic = PlayerPrefs.GetFloat("MusicVol", 0.75f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVol", 0.75f);

        // Применяем значения к слайдерам
        musicSlider.value = savedMusic;
        sfxSlider.value = savedSFX;

        // Сразу выставляем громкость в миксере при старте
        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
    }

    public void SetMusicVolume(float value)
    {
        // Превращаем 0...1 от слайдера в -80...20 децибел для миксера
        // Mathf.Log10(value) * 20 — это стандартная формула для звука
        mainMixer.SetFloat("MusicVol", Mathf.Log10(value) * 20);
        
        // Сохраняем выбор игрока
        PlayerPrefs.SetFloat("MusicVol", value);
    }

    public void SetSFXVolume(float value)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat("SFXVol", value);
    }
}