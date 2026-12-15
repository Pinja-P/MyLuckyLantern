using UnityEngine;
using UnityEngine.SceneManagement;

public class EndToMenu : MonoBehaviour
{
    public int nextSceneIndex;
    public void LoadNextScene()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneIndex);
        Debug.Log("Load Game");
        AudioManager.audioManager.musicSource.Stop(); AudioManager.audioManager.PlayMusic("Ambience");
    }
}
