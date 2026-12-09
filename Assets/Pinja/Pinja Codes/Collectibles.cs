using TMPro;
using UnityEngine;

public class Collectibles : MonoBehaviour
{

    private int pineconeAmount;
    public TMP_Text counterText;
    public GameObject PineconeCounter;
    public ParticleSystem YayPinecone = null;

    private void Start()
    {
        PineconeCounter.SetActive(false);
    }


    // Pinecone collectables
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Käpy") && collision.gameObject.activeSelf == true)
        {
            collision.gameObject.SetActive(false);
            pineconeAmount += 1;
            counterText.text = "Pinecones: " + pineconeAmount + "/10";
            PineconeCounter.SetActive(true);
            YayPinecone.Play();
            AudioManager.audioManager.PlaySFX("Pinecone_PickUp");
        }
    }

}
