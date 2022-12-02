using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    bool facingRight = true;
    [SerializeField] Animator animator;
    [SerializeField] PlayerInventory playerInventory;
    Transform item;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerInventory = PlayerInventory.FindObjectOfType<PlayerInventory>();
    }

    public void ActivateHammering()
    {
        this.animator.SetBool("Hammering", true);
    }

    public void DeactivateHammering()
    {
        this.animator.SetBool("Hammering", false);
        Iddle();
    }

    public void ActivateTableHammering()
 {
        this.animator.SetBool("TableHammering", true);
    }

    public void DeactivateTableHammering()
    {
        this.animator.SetBool("TableHammering", false);
        Iddle();
    }

    public void Move(string direction)
    {
        switch (direction)
        {
            case "right":
                MoveRight();
            break;
            case "left":
                MoveLeft();
            break;
            case "up":
                MoveUp();
            break;
            case "down":
                MoveDown();
            break;
            case "iddle":
                Iddle();
            break;
        }
    }

    void MoveUp()
    {
        this.animator.SetBool("walkingUp", true);
        this.animator.SetBool("walkingDown", false);
        this.animator.SetBool("walkingSide", false);
    }

    void MoveDown()
    {
        this.animator.SetBool("walkingUp", false);
        this.animator.SetBool("walkingDown", true);
        this.animator.SetBool("walkingSide", false);
    }

    void MoveRight()
    {
        this.animator.SetBool("walkingUp", false);
        this.animator.SetBool("walkingDown", false);
        this.animator.SetBool("walkingSide", true);
        if (!facingRight)
        {
            Flip();
        }
    }

    void MoveLeft()
    {
        this.animator.SetBool("walkingUp", false);
        this.animator.SetBool("walkingDown", false);
        this.animator.SetBool("walkingSide", true);
        if (facingRight)
        {
            Flip();
        }
    }

    void Iddle()
    {
        this.animator.SetBool("walkingUp", false);
        this.animator.SetBool("walkingDown", false);
        this.animator.SetBool("walkingSide", false);
    }

    void Flip()
    {
        Vector3 currentScale = this.transform.localScale;
        currentScale.x *= -1;
        this.transform.localScale = currentScale;
        facingRight = !facingRight;
    }
}
