using UnityEngine;
using TMPro;
using System.Collections;
public class MouseTalk : MonoBehaviour
{
    public GameObject selfTalkUI;
    public TMP_Text textComponent;
    public string[] lines = {"Its scary here.", "Oh no!", "I need to keep going."};
    public float interval = 5f;
    public float displayDuration = 5f;
    public int randomIndex;
    public float textSpeed = 0f;
    void Start() 
    {
        textComponent.text = string.Empty;
        selfTalkUI.SetActive(false);
        StartCoroutine(ShowSelfTalk());
    }
    IEnumerator ShowSelfTalk()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            selfTalkUI.SetActive(true);
            RandomizeIndex();
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine(randomIndex));
            yield return new WaitForSeconds(displayDuration);
            selfTalkUI.SetActive(false);
            Debug.Log("Self talk displayed");    
        }
        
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