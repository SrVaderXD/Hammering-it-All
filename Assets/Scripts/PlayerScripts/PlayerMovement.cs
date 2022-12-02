using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    Touch touch;
    DetectTouch detectTouch;
    Transform target;
    Transform currentTarget;
    Path path;
    Seeker seeker;

    AILerp ai;
    PlayerAnimation playerAnimation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        detectTouch = FindObjectOfType<DetectTouch>();
        seeker = GetComponent<Seeker>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
        
        ai = GetComponent<AILerp>();
    }
    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
        }
    }
    void Update()
    {
        SetDirections();
    }
    void FixedUpdate()
    {
        BeingTouched();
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
            }
        }
    }

    void FollowPath()
    {
        if (currentTarget != null)
            seeker.StartPath(rb.position, currentTarget.position, OnPathComplete);
    }

    void SetDirections()
    {
        if (ai.velocity.x > 0f && ai.remainingDistance > 1)
        {
            playerAnimation.Move("right");
        }
        else if (ai.velocity.x < 0f && ai.remainingDistance > 1)
        {
            playerAnimation.Move("left");
        }else if (ai.velocity.y > 0f && ai.remainingDistance > 1)
        {
            playerAnimation.Move("up");
        }
        else if (ai.velocity.y < 0f && ai.remainingDistance > 1)
        {
            playerAnimation.Move("down");
        }
        else
        {
            playerAnimation.Move("iddle");
        }
    }
}