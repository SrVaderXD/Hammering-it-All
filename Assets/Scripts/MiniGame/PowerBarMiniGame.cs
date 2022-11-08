using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerBarMiniGame : MonoBehaviour
{
    [SerializeField] bool inMiniGame;

    //GETTERS
    public bool GetInMiniGame()
    {
        return this.inMiniGame;
    }

    //SETTERS
    public void SetInMiniGame(bool inMiniGame)
    {
        this.inMiniGame = inMiniGame;
    }

    public void StartMiniGame()
    {

    }
}
