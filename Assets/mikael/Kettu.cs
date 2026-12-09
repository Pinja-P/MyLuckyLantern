using System;
using System.Collections;
using UnityEngine;

public class Kettu : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float waitTime = 2f; // kuinka kauan kettu odottaa
    public float pauseAfterLoseSight = 1f; // kuinka kauan kettu odottaa ennen kuin palaa partiointiin, kun se menettää pelaajan näkyvistä
    public GameObject PointA;
    public GameObject PointB;
    public GameObject AttackHitBox;
    public Animator animator;

    public GameObject targetPlayer;
    private Vector2 startPosition;
    public bool patrol = true;
    public bool Chase = false;
    
   


    private Transform currentTarget;
    private Transform playerTransform;
    private float waitCounter; // laskee kuinka kauan kettu on odottanut

    void Start()
    {
        startPosition = transform.position;
        currentTarget = PointB.transform;
        waitCounter = waitTime;
       
    }

    void Update()
    {
        if (patrol)
        {

            if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
            {

                waitCounter -= Time.deltaTime;


                if (waitCounter <= 0f)
                {
                    if (currentTarget == PointB.transform)
                    {
                        currentTarget = PointA.transform;
                    }
                    else
                    {
                        currentTarget = PointB.transform;
                    }

                    waitCounter = waitTime;
                }
            }
                else
                {

                    MoveAndRotateTowards(currentTarget.position, moveSpeed);
                }
        }

        else if (Chase && targetPlayer != null)
        {
            MoveAndRotateTowards(targetPlayer.transform.position, moveSpeed * 2);

            

        }




        void MoveAndRotateTowards(Vector2 targetPos, float speed)
        {
            
            transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            animator.SetBool("ANIM_Fox_Run", false);
            animator.SetBool("ANIM_Fox_Idle", false);
            animator.SetBool("ANIM_Fox_Walk", true);


            if (targetPos.x > transform.position.x)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, 0f); 
            }
            else if (targetPos.x < transform.position.x)
            {
                transform.rotation = Quaternion.Euler(0f, 180f, 0f); 
            }
        }
    }
    public void StartChasing(Transform player)
    {
        Chase = true;
        patrol = false;
        targetPlayer = player.gameObject;
        currentTarget = playerTransform;
        animator.SetBool("ANIM_Fox_Idle", false);
        animator.SetBool("ANIM_Fox_Run", true);
        animator.SetBool("ANIM_Fox_Walk", false);
    }

    public void StopChasing()
    {
        if(!Chase) return;
        Chase = false;
        targetPlayer = null;
        StartCoroutine(PauseBeforePatrol());

    }
    private IEnumerator PauseBeforePatrol()
    {
        yield return new WaitForSeconds(pauseAfterLoseSight);
        patrol = true;
        waitCounter = waitTime;
        float distToA = Vector2.Distance(transform.position, PointA.transform.position);
        float distToB = Vector2.Distance(transform.position, PointB.transform.position);
        animator.SetBool("ANIM_Fox_Idle", true);
        animator.SetBool("ANIM_Fox_Run", false);
        animator.SetBool("ANIM_Fox_Walk", false);
        currentTarget = (distToA < distToB) ? PointA.transform : PointB.transform;
    }
    public void AfterPlayerDeath()
    {
        StopAllCoroutines();
        Chase = false;
        patrol = true;
        targetPlayer = null;
        transform.position = startPosition;
        currentTarget = PointB.transform;
        if (AttackHitBox != null) AttackHitBox.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            animator.SetTrigger("ANIM_Fox_Attack");
        }
    }
    public void EnableHitbox()
    {
        if (AttackHitBox != null) AttackHitBox.SetActive(true);
    }

    public void DisableHitbox()
    {
        if (AttackHitBox != null) AttackHitBox.SetActive(false);
    }
}


