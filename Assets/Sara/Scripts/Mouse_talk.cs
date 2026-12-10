using UnityEngine;
using TMPro;
using System.Collections;
public class MouseTalk : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds5 = new WaitForSeconds(5f);
    public GameObject selfTalkUI;
    public TMP_Text textComponent;
    public string[] lines = {"Its scary here.", "Oh no!", "I need to keep going."};
    public int randomIndex;
    public float textSpeed = 0f;
    private bool isShowing;
    private Coroutine showRoutine;

    void Start() 
    {
        if (textComponent != null)
        {
            textComponent.text = string.Empty;
        }

        if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isShowing &&
            (other.CompareTag("SelfTalkTrigger") || other.CompareTag("SeltalkTrigger")))
        {
            ShowSelfTalkFromTrigger();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("SelfTalkTrigger") || other.CompareTag("SeltalkTrigger"))
        {
            HideSelfTalk();
        }
    }

    public void ShowSelfTalkFromTrigger()
    {
        if (!isShowing)
        {
            showRoutine = StartCoroutine(ShowSelfTalk());
        }
    }

    public void HideSelfTalk()
    {
        if (showRoutine != null)
        {
            StopCoroutine(showRoutine);
            showRoutine = null;
        }

        isShowing = false;

        if (textComponent != null)
        {
            textComponent.text = string.Empty;
        }

        if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(false);
        }
    }

    IEnumerator ShowSelfTalk()
    {
            isShowing = true;
            if (selfTalkUI != null)
                {
                    selfTalkUI.SetActive(true);
                }

            RandomizeIndex();

            if (textComponent != null)
                {
                    textComponent.text = string.Empty;
                    yield return StartCoroutine(TypeLine(randomIndex));
                }

            yield return _waitForSeconds5;

            if (selfTalkUI != null)
                {
                    selfTalkUI.SetActive(false);
                }

            isShowing = false;
    }

    void RandomizeIndex()
    {
        randomIndex = Random.Range(0, lines.Length);
    }

    IEnumerator TypeLine(int randomIndex)
        {
            foreach (char C in lines[randomIndex].ToCharArray())
                {
                    textComponent.text += C;
                    yield return new WaitForSeconds(textSpeed);
                }
        }

}