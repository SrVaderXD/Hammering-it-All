using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class movement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float nextWayPointDistance = -3f;
    Rigidbody2D rb;
    Touch touch;
    detectTouch detectTouch;
    Transform target;
    Transform currentTarget;
    Path path;
    int currentWayPoint = 0;
    bool reachedEndOfPath = false;
    Seeker seeker;

    private Inventory inventory;
    [SerializeField] private UI_Inventory uiInventory;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        detectTouch = FindObjectOfType<detectTouch>();
        seeker = GetComponent<Seeker>();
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

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Anvil"))
        {
            Debug.Log("Open Anvil Menu");
        }
        else if (col.gameObject.CompareTag("Furnace1"))
        {
            Debug.Log("Open Furnace1 Menu");
        }
        else if (col.gameObject.CompareTag("Furnace2"))
        {
            Debug.Log("Open Furnace2 Menu");
        }
        else if (col.gameObject.CompareTag("SmithingTable"))
        {
            Debug.Log("Open SmithingTable Menu");
        }
        else if (col.gameObject.CompareTag("MiscChest"))
        {
            inventory = new Inventory();
            uiInventory.SetInventory(inventory, Item.ItemType.Misc, true);
            Debug.Log("Open MiscChest Menu");
        }
        else if (col.gameObject.CompareTag("IngotPile"))
        {
            inventory = new Inventory();
            uiInventory.SetInventory(inventory, Item.ItemType.Ingot, true);
            Debug.Log("Open IngotPile Menu");
        }
    }

    void BeingTouched()
    {
        if ((Input.touchCount > 0) && (Input.GetTouch(0).phase == TouchPhase.Began))
        {
            touch = Input.GetTouch(0);
            target = detectTouch.DetectTouchedObject(touch);

            if (currentTarget == null || currentTarget != target)
            {
                currentTarget = target;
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
}