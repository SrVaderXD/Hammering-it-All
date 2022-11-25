using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Hammering(bool state)
    {
        this.animator.SetBool("Hammering", state);
    }

    public void Iddle(bool state)
    {
        this.animator.SetBool("Iddle", state);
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
