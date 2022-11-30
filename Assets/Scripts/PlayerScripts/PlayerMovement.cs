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
    PlayerAnimation playerAnimation;
    bool right = false;
    bool left = false;
    bool up = false;
    bool down = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        detectTouch = FindObjectOfType<DetectTouch>();
        seeker = GetComponent<Seeker>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
    }
    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        BeingTouched();
        AStarMove();
        SetDirections();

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
                FollowPath();
                ResetDirection();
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

    void SetDirections()
    {
        if (rb.velocity.x > 0f && !left)
        {
            playerAnimation.Move("right");
            right = true;
        }
        else if (rb.velocity.x < 0f && !right)
        {
            playerAnimation.Move("left");
            left = true;
        }else if (rb.velocity.y > 0f && !true)
        {
            playerAnimation.Move("up");
            up = true;
        }
        else if (rb.velocity.y < 0f && !true)
        {
            playerAnimation.Move("down");
            down = true;
        }
        else
        {
            playerAnimation.Move("iddle");
        }
    }
    void ResetDirection()
    {
        right = false;
        left = false;
        up = false;
        down = false;
        Debug.Log("reseted");
    }
}