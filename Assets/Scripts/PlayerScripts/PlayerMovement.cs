using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float nextWayPointDistance = -3f;
    Rigidbody2D rb;
    Touch touch;
    DetectTouch detectTouch;
    Transform target;
    Transform currentTarget;
    Path path;
    int currentWayPoint = 0;
    bool reachedEndOfPath = false;
    Seeker seeker;
    [SerializeField] Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        detectTouch = FindObjectOfType<DetectTouch>();
        seeker = GetComponent<Seeker>();
        animator = GetComponent<Animator>();
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    void FixedUpdate()
    {
        BeingTouched();
        AStarMove();
    }

    void BeingTouched()
    {
        if ((Input.touchCount > 0) && (Input.GetTouch(0).phase == TouchPhase.Began))
        {
            touch = Input.GetTouch(0);
            target = detectTouch.DetectTouchedObject(touch);

            if (target == null)
                return;
                
            if (currentTarget == null || currentTarget != target)
            {
                currentTarget = target;
                // Move();
                FollowPath();
            }
        }
    }

    void AStarMove()
    {
        if (path == null)
            return;

        if (currentWayPoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            target = null;
            return;
        }

        else
        {
            reachedEndOfPath = false;
        }

        Vector2 direction = ((Vector2)path.vectorPath[currentWayPoint] - rb.position).normalized;
        Vector2 velocity = direction * speed;

        rb.velocity = velocity;

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWayPoint]);

        if (distance <= nextWayPointDistance)
        {
            currentWayPoint++;
        }
    }

    void FollowPath()
    {
        if (currentTarget != null)
            seeker.StartPath(rb.position, currentTarget.position, OnPathComplete);
    }

    void Move(){
        Vector3 horizontalMovement = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f);
        transform.position += horizontalMovement * Time.deltaTime;
        if(Input.GetAxis("Horizontal") > 0f){
            animator.SetBool("walkHorizontal", true);
            transform.eulerAngles = new Vector3(0f,0f,0f);
            Debug.Log("1111111");
        }
        if(Input.GetAxis("Horizontal") < 0f){
            animator.SetBool("walkHorizontal", true);
            transform.eulerAngles = new Vector3(0f,180f,0f);
            Debug.Log("2222222");
        }
        if(Input.GetAxis("walkHorizontal") == 0f){
            animator.SetBool("walk", false);
            Debug.Log("333333333");
        }
    }
}