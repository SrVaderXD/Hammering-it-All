using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FurnaceState : MonoBehaviour
{
    [SerializeField] bool isBroken;

    public bool GetIsBroken()
    {
        return isBroken;
    }

    public void FixFurnace()
    {
        isBroken = false;
    }

}
