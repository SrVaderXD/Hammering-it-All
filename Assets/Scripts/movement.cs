using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class movement : MonoBehaviour
{
    [SerializeField] float speed;
    Rigidbody2D rb;
    Touch touch;
    Vector3 touchPosition, destination;
    bool isMoving;
    float previousDistanceToTouchPos, currentDistanceToTouchPos;
    detectTouch detectTouch;

    public Transform target;
    public float nextWayPointDistance = -3f;
    Path path;
    int currentWayPoint = 0;
    bool reachedEndOfPath = false;
    Seeker seeker;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        detectTouch = FindObjectOfType<detectTouch>();
        seeker = GetComponent<Seeker>();

        seeker.StartPath(rb.position, target.position, OnPathComplete);
    }

    void OnPathComplete(Path p) 
    {
        if(!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    void FixedUpdate()
    {
        //moveToTouch();
        AStarMove();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        Debug.Log("Colliding!!");
    }

    private void moveToTouch()
    {
        if (isMoving)
        {
            currentDistanceToTouchPos = (touchPosition - transform.position).magnitude;
        }

        if ((Input.touchCount > 0) && (Input.GetTouch(0).phase == TouchPhase.Began))
        {
            touch = Input.GetTouch(0);
            if (detectTouch.detectTouched(touch))
            {
                previousDistanceToTouchPos = 0f;
                currentDistanceToTouchPos = 0f;
                isMoving = true;
                touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
                touchPosition.z = 0f;
                destination = (touchPosition - transform.position).normalized;
                rb.velocity = new Vector2
                (
                    destination.x * speed,
                    destination.y * speed
                );
            }
        }

        if (currentDistanceToTouchPos > previousDistanceToTouchPos)
        {
            isMoving = false;
            rb.velocity = Vector2.zero;
        }

        if (isMoving)
        {
            previousDistanceToTouchPos = (touchPosition - transform.position).magnitude;
        }
    }

    void AStarMove()
    {
        if (path == null)
            return;
        
        if (currentWayPoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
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
}