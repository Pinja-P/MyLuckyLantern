using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class Dialogue_system : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public GameObject mouseImage;
    public GameObject owlImage;
    public GameObject LanternUI;
    private bool mouseImageActive = true;
    public float textSpeed = 0.1f;
    private int index;
    public GameObject DialogueUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponent.text = string.Empty;
        StartDialogue();
        mouseImage.SetActive(true); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current!= null &&Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
        {
            index = 0;
            StartCoroutine(TypeLine());
         }

    IEnumerator TypeLine()
        {
            foreach (char C in lines[index].ToCharArray())
                {
                    textComponent.text += C;
                    yield return new WaitForSeconds(textSpeed);
                }
        }

    void NextLine()
        {
            if (index < lines.Length - 1)
                {
                    index++;
                    textComponent.text = string.Empty;
                    StartCoroutine(TypeLine());
                    SwitchImage();
                }
                else
                {
                    EndDialogue();
                    OnDestroy();
                }
        }

    void EndDialogue()
        {
            Destroy(DialogueUI);
            AudioManager.audioManager.musicSource.Stop();
        }
    void OnDestroy()
        {
            LanternUI.SetActive(true);
        }

    public void SwitchImage()
        {
            mouseImageActive = !mouseImageActive;

            mouseImage.SetActive(mouseImageActive);
            owlImage.SetActive(!mouseImageActive);
            
        }
}
