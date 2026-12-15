using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public int nextSceneIndex; // Index of the next scene to load after the cutscene
    public GameObject SettingsUI;
    public GameObject MenuUI;
    public GameObject CreditsUI;

    public void StartGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneIndex);
        AudioManager.audioManager.musicSource.Stop(); AudioManager.audioManager.PlayMusic("Cut_Scene_Music");
    }

    public void LoadGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneIndex);
        Debug.Log("Load Game");
        AudioManager.audioManager.musicSource.Stop(); AudioManager.audioManager.PlayMusic("Ambience");
    }

    public void OpenSettings()
    {
        AudioManager.audioManager.PlaySFX("Button");
        MenuUI.SetActive(false);
        SettingsUI.SetActive(true);
    }
    public void CloseSettings()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SettingsUI.SetActive(false);
        MenuUI.SetActive(true);    
    }
    public void OpenCredits()
    {
        AudioManager.audioManager.PlaySFX("Button");
        MenuUI.SetActive(false);
        CreditsUI.SetActive(true);
    }
    public void CloseCredits()
    {
        AudioManager.audioManager.PlaySFX("Button");
        MenuUI.SetActive(true);
        CreditsUI.SetActive(false);
    }
    public void QuitGame()
    {
        AudioManager.audioManager.PlaySFX("Button");
        Application.Quit();
        Debug.Log("Quit");
    }
}
