using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RequestTimer : MonoBehaviour
{
    public GameObject timerPanel;
    public Slider timerBar;
    //UI_Request uI_Request;

    void Start()
    {
        //StartCoroutine(DestroyOrder());
        //uI_Request = FindObjectOfType<UI_Request>();
    }

    IEnumerator DestroyOrder()
    {
        yield return new WaitForSeconds(3);
        Destroy(this.gameObject);
    }
}