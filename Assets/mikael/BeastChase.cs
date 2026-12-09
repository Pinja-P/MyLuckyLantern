using Unity.VisualScripting;
using UnityEngine;

public class BeastChase : MonoBehaviour
{
    public float moveSpeed = 2f;
    public GameObject targetPlayer;
    public GameObject BeastHand;
    public GameObject AttackBoxHit;
    public Animator animator;




    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player");
        
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPlayer.transform.position, moveSpeed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            /*if(BeastHand != null) BeastHand.SetActive(true); */
            animator.SetTrigger("grapple");

            Debug.Log("Player collided with BeastChase");
        }
    }
    public void AfterPlayerDeath()   
    {   
        Destroy(gameObject);
    }
    public void EnableAttackHitbox()
    {
        if (AttackBoxHit != null) AttackBoxHit.SetActive(true);
    }
    public void DisableAttackHitbox()
    {
        if (AttackBoxHit != null) AttackBoxHit.SetActive(false);
    }
}
