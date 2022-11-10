using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PowerBarMiniGame : MonoBehaviour
{
    [SerializeField] bool inMiniGame;
    [SerializeField] Image powerBarMask;
    [SerializeField] float barSpeed = 1f;
    float maxPowerBarValue = 100f;
    float currentPowerBarValue = 0f;
    bool powerIsIncreasing = true;
    bool barOn = true;
    GameObject miniGameCanvas;

    void Start()
    {
        miniGameCanvas = GameObject.Find("MiniGameCanvas");
        miniGameCanvas.SetActive(false);
    }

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
        miniGameCanvas.SetActive(true);
        barOn = true;
        StartCoroutine(UpdatePowerBar());
    }

    IEnumerator UpdatePowerBar()
    {
        while (barOn)
        {
            if (!powerIsIncreasing)
            {
                currentPowerBarValue -= barSpeed;

                if (currentPowerBarValue <= 0)
                {
                    powerIsIncreasing = true;
                }
            }

            if (powerIsIncreasing)
            {
                currentPowerBarValue += barSpeed;

                if (currentPowerBarValue >= maxPowerBarValue)
                {
                    powerIsIncreasing = false;
                }
            }

            float fill = currentPowerBarValue / maxPowerBarValue;
            powerBarMask.fillAmount = fill;
            yield return new WaitForSeconds(0.02f);

            if (Input.touchCount > 0)
            {
                SetQuality();
                barOn = false;
                StartCoroutine(TurnOffPowerBar());
            }
        }
        yield return null;
    }

    IEnumerator TurnOffPowerBar()
    {
        yield return new WaitForSeconds(1f);
        this.gameObject.SetActive(false);
        miniGameCanvas.SetActive(false);
        SetInMiniGame(false);
    }

    public void SetQuality()
    {
        Debug.Log("Setting quality to item");
    }
}