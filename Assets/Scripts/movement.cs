using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    [SerializeField] public float speed;
    Rigidbody2D rb;
    Touch touch;
    Vector3 touchPosition, destination;
    bool isMoving;
    float previousDistanceToTouchPos, currentDistanceToTouchPos;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveToTouch();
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
            detectTouched(touch);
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

    private void detectTouched(Touch touch)
    {
        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit raycastHit;
        Debug.DrawRay(ray.origin, ray.direction * 100, Color.yellow, 0.2f);
        if (Physics.Raycast(ray, out raycastHit))
        {
            if (raycastHit.collider.CompareTag("TouchableObject"))
            {
                Debug.Log("Destination touched!!");
                //return true;
            }
        }
        //else
            //return false;
    }
}