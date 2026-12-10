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
    private int previousRandomIndex = -1;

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

        if (textComponent == null)
        {
            isShowing = false;
            showRoutine = null;
            yield break;
        }

        textComponent.text = string.Empty;

        if (lines == null || lines.Length == 0)
        {
            isShowing = false;
            showRoutine = null;
            yield break;
        }

        RandomizeIndex();
        yield return StartCoroutine(TypeLine(randomIndex));
        yield return _waitForSeconds5;

        if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(false);
        }

        textComponent.text = string.Empty;
        isShowing = false;
        showRoutine = null;
    }

    void RandomizeIndex()
    {
        if (lines.Length == 1)
        {
            randomIndex = 0;
            previousRandomIndex = 0;
            return;
        }

        int nextIndex;
        do
        {
            nextIndex = Random.Range(0, lines.Length);
        }
        while (nextIndex == previousRandomIndex);

        randomIndex = nextIndex;
        previousRandomIndex = nextIndex;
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