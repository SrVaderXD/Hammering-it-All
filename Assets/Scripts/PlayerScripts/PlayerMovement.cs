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
    [SerializeField] Animator animator;
    AILerp ai;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        detectTouch = FindObjectOfType<DetectTouch>();
        seeker = GetComponent<Seeker>();
        animator = GetComponent<Animator>();
        ai = GetComponent<AILerp>();
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
        }
    }

    void FixedUpdate()
    {
        BeingTouched();
        Debug.Log(ai.remainingDistance);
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
}