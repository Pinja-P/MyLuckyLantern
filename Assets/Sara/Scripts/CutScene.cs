using UnityEngine;
using UnityEngine.SceneManagement;

public class CutScene : MonoBehaviour
{
    public int nextSceneIndex; // Index of the next scene to load after the cutscene
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void loadScene()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneIndex);
    }
}
