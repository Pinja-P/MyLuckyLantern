using UnityEngine;
using UnityEngine.SceneManagement;

public class CutScene : MonoBehaviour
{
    public int nextSceneIndex;

    public void LoadNextScene()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneIndex);
        Debug.Log("Load Game");
    }
}
