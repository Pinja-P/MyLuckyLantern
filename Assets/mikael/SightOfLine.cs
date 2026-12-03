using System.Collections;
using UnityEngine;

public class SightOfLine : MonoBehaviour
{
    public Kettu KettuScript;
    

   

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision.gameObject.GetComponent<PlayerMovement>().IsHiding == false)
        {
           


                KettuScript.StartChasing(collision.transform);
            
        }
        else
        {
            if (collision.CompareTag("Player") && collision.gameObject.GetComponent<PlayerMovement>().IsHiding == true)
            {
                KettuScript.StopChasing();
               
            }
        }
    }

  
}