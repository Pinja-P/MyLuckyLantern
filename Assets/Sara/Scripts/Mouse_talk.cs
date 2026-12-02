using UnityEngine;
using TMPro;
using System.Collections;
public class MouseTalk : MonoBehaviour
{
    public GameObject selfTalkUI;
    public TextMeshProUGUI textComponent;
    public string[] lines = {"Its scary here.", "Oh no!", "I need to keep going."};
    public float interval = 5f;
    public float displayDuration = 5f;
    public int index;
    public float textSpeed = 0f;
    void Start() 
    {
        selfTalkUI.SetActive(false);
        StartCoroutine(ShowSelfTalk());
    }
    IEnumerator ShowSelfTalk()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            int randomIndex = Random.Range(0, lines.Length);
            textComponent.text = lines[randomIndex];
            selfTalkUI.SetActive(true);
            StartCoroutine(TypeLine());
            yield return new WaitForSeconds(displayDuration);
            selfTalkUI.SetActive(false);
            Debug.Log("Self talk displayed");    
        }
        
    }
    IEnumerator TypeLine()
    {
        foreach (char C in lines[index].ToCharArray())
        {
            textComponent.text += C;
            yield return new WaitForSeconds(textSpeed);
        }
    }

}