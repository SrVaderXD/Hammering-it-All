using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderTimer : MonoBehaviour
{
    public GameObject timerPanel;
    public Slider timerBar;

    void Start()
    {
        //StartCoroutine(DestroyOrder());
    }

    IEnumerator DestroyOrder()
    {
        yield return new WaitForSeconds(3);
        Destroy(this.gameObject);
    }
}