using Unity.VisualScripting;
using UnityEngine;

public class BeastChase : MonoBehaviour
{
    public float moveSpeed = 2f;
    public GameObject currentTarget;
    public GameObject AttackBoxHit;
    public Animator animator;
    public bool isGrapping = false;



    void Start()
    {
        currentTarget = GameObject.FindGameObjectWithTag("Player");
        
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.transform.position, moveSpeed * Time.deltaTime);
        AnimationHandler();

    }
    public void AnimationHandler()
    {
        if (isGrapping || currentTarget == null)
        {
            animator.SetBool("Chase", false);
            return;
        }
        bool isMoving = Mathf.Abs(transform.position.x) >= 0.1f ||
                      Mathf.Abs(transform.position.y) >= 0.1f;
        animator.SetBool("Chase", isMoving);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isGrapping)
        {
            isGrapping = true;
            animator.SetTrigger("grapple");

            Debug.Log("Player collided with BeastChase");
        }
    }
    public void AfterPlayerDeath()   
    {   
        Destroy(gameObject);
    }
  
}
