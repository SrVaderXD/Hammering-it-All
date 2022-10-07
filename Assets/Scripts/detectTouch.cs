using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class detectTouch : MonoBehaviour
{
    public Transform DetectTouchedObject(Touch touch)
    {
        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit raycastHit;
        Debug.DrawRay(ray.origin, ray.direction * 100, Color.yellow, 0.2f);
        if (Physics.Raycast(ray, out raycastHit))
        {
            if (raycastHit.collider.CompareTag("TouchableObjectA"))
            {
                Debug.Log("Destination A");
                return GameObject.FindGameObjectsWithTag("TouchableObjectA")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("TouchableObjectB"))
            {
                Debug.Log("Destination B");
                return GameObject.FindGameObjectsWithTag("TouchableObjectB")[0].transform.Find("Waypoint");
            }
            else
                return null;
        }
        return null;
    }
}
