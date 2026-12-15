using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    public bool GameIsPaused = false;
    public GameObject pauseMenuUI;
    public GameObject menuSelection;
    public GameObject settingsUI;
    //public AudioManager audioManager;


    public void SliderMusicVolume(float value)
    {
        AudioManager.audioManager.musicSource.volume = value;
    }
    public void SliderSFXVolume(float value)
    {
        AudioManager.audioManager.sfxSource.volume = value;
    }
    public void ToggleMusicVolume(bool isOn)
    {
        if (isOn)
        {
            AudioManager.audioManager.musicSource.volume = 0f;
        }
        else
        {
            AudioManager.audioManager.musicSource.volume = 1f;
        }
    }
    public void ToggleSFXVolume(bool isOn)
    {
        if (isOn)
        {
            AudioManager.audioManager.sfxSource.volume = 0f;
        }
        else
        {
            AudioManager.audioManager.sfxSource.volume = 1f;
        }
    }
    void Update()
    {
        if (Keyboard.current!= null &&Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    public void Resume()
    {
        AudioManager.audioManager.PlaySFX("Button");
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }
    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }
    public void OpenSettings()
    {
        AudioManager.audioManager.PlaySFX("Button");
        menuSelection.SetActive(false);
        settingsUI.SetActive(true);

        Debug.Log($"Audiomanager: {AudioManager.audioManager}");
        Debug.Log($"Music Source: {AudioManager.audioManager.musicSource}");
        Debug.Log($"musicSlider: {_musicSlider}");

        _musicSlider.value = AudioManager.audioManager.musicSource.volume;
        _sfxSlider.value = AudioManager.audioManager.sfxSource.volume;
    }
    public void CloseSettingsUI()
    {
        AudioManager.audioManager.PlaySFX("Button");
        settingsUI.SetActive(false);
        menuSelection.SetActive(true);
    }
    public void ReturnMainMenu()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}