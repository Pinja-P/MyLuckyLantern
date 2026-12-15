using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEnd : MonoBehaviour
{
    public int nextSceneIndex;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene(nextSceneIndex);
        AudioManager.audioManager.musicSource.Stop();
        AudioManager.audioManager.PlayMusic("Cut_Scene_Music");
    }
}
