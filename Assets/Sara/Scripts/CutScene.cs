using UnityEngine;
using UnityEngine.SceneManagement;

public class CutScene : MonoBehaviour
{
    public int nextSceneIndex;
    public Animator NextPageAnimator;
    public AnimationClip NextPageAnimation;
    public Animator FadeAnimator;
    public AnimationClip fadeAnimation;
    public GameObject fadeImage;

    public void Start()
    {
        FadeAnimator.Play(fadeAnimation.name);
    }
    public void LoadNextScene()
    {
        AudioManager.audioManager.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneIndex);
        Debug.Log("Load Game");
        AudioManager.audioManager.musicSource.Stop(); AudioManager.audioManager.PlayMusic("Ambience");
    }

    public void NextPage()
    {
        AudioManager.audioManager.PlaySFX("Button");
        fadeImage.SetActive(false);
        NextPageAnimator.Play(NextPageAnimation.name);
    }
}
