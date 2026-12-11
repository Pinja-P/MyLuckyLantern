using System;
using System.Collections;
using UnityEngine;

public class Kettu : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float waitTime = 2f; // kuinka kauan kettu odottaa
    public float pauseAfterLoseSight = 1f; // kuinka kauan kettu odottaa ennen kuin palaa partiointiin
    public GameObject PointA;
    public GameObject PointB;
    public GameObject AttackHitBox;
    public Animator animator;
    public GameObject targetPlayer;

    private Vector2 startPosition;
    public bool patrol = true;
    public bool Chase = false;
    private bool isAttacking = false;
    private PlayerMovement playerMovementScript;
    private Transform currentTarget;
    private float waitCounter;

    void Start()
    {   
        startPosition = transform.position;
        currentTarget = PointB.transform;
        waitCounter = waitTime;
    }

    void Update()
    {
       
        if (isAttacking)
        {
            AnimationHandler();
            return;
        }

        if (patrol)
        {
            if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
            {
                waitCounter -= Time.deltaTime;
                if (waitCounter <= 0f)
                {
                    currentTarget = (currentTarget == PointB.transform) ? PointA.transform : PointB.transform;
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

        AnimationHandler();
    }

    void MoveAndRotateTowards(Vector2 targetPos, float speed)
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (targetPos.x > transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (targetPos.x < transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }

    public void StartChasing(Transform player)
    {
        if (!Chase) AudioManager.audioManager.PlaySFX("Fox_Chase");
        Chase = true;
        patrol = false;
        targetPlayer = player.gameObject;
        currentTarget = player; 
    }

    public void StopChasing()
    {
        if (!Chase) return;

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
        currentTarget = (distToA < distToB) ? PointA.transform : PointB.transform;
    }

    public void AfterPlayerDeath()
    {
        StopAllCoroutines();
        isAttacking = false; 
        Chase = false;
        patrol = true;
        targetPlayer = null;
        transform.position = startPosition;
        currentTarget = PointB.transform;
        if (AttackHitBox != null) AttackHitBox.SetActive(false);
        if (playerMovementScript != null)
        {
            playerMovementScript.IsHiding = false;
            playerMovementScript = null;
        }
    }

    public void AnimationHandler()
    {
        
        if (isAttacking || currentTarget == null)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        bool isMoving = Mathf.Abs(transform.position.x - currentTarget.position.x) >= 0.1f ||
                        Mathf.Abs(transform.position.y - currentTarget.position.y) >= 0.1f;
        animator.SetBool("isWalking", isMoving);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("Player") && !isAttacking)
        {
            isAttacking = true; 
            animator.SetTrigger("IsAttacking");
            
        }
        playerMovementScript = collision.GetComponent<PlayerMovement>();
        if(playerMovementScript != null)
        {
            playerMovementScript.IsHiding = true;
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

    
    public void FinishAttack()
    {
        isAttacking = false;
        if (playerMovementScript != null)
        {
            playerMovementScript.IsHiding = false;
            playerMovementScript = null;
        }
    }
}
