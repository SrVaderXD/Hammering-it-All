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
    int numberOfMiniGames;
    List<float> qualities = new List<float>();
    string placeToStartMiniGame;
    MeltedIngotProcessor meltedIngotProcessor;
    MiscProcessor miscProcessor;
    Assembler assembler;
    PlayerAnimation playerAnimation;

    void Start()
    {
        miniGameCanvas = GameObject.Find("MiniGameCanvas");
        miniGameCanvas.SetActive(false);
        meltedIngotProcessor = FindObjectOfType<MeltedIngotProcessor>();
        miscProcessor = FindObjectOfType<MiscProcessor>();
        assembler = FindObjectOfType<Assembler>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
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

    public void StartMiniGame(int timesWillPlay, string placeToStartMiniGame)
    {
        miniGameCanvas.SetActive(true);
        this.placeToStartMiniGame = placeToStartMiniGame;
        numberOfMiniGames = timesWillPlay;
        barOn = true;
        currentPowerBarValue = Random.Range(0, 101);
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
                    currentPowerBarValue = 0;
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

            if ((Input.touchCount > 0) && (Input.GetTouch(0).phase == TouchPhase.Began))
            {
                AddQualityToList(fill);
                barOn = false;
                numberOfMiniGames--;
                StartCoroutine(TurnOffPowerBar());
            }
        }
        yield return null;
    }

    IEnumerator TurnOffPowerBar()
    {
        yield return new WaitForSeconds(1f);
        if (numberOfMiniGames > 0)
        {
            miniGameCanvas.SetActive(false);
            StartMiniGame(numberOfMiniGames, placeToStartMiniGame);
        }

        else
        {
            miniGameCanvas.SetActive(false);
            SetInMiniGame(false);
            playerAnimation.Hammering(false);
            if (placeToStartMiniGame == "Anvil")
                meltedIngotProcessor.CreateBlade(AverageQuality());

            else if (placeToStartMiniGame == "Smithing Table")
                miscProcessor.CreateHilt(AverageQuality());

            else if (placeToStartMiniGame == "Assembler")
                assembler.AssembleItems(AverageQuality());
        }
    }

    void AddQualityToList(float quality)
    {
        qualities.Add(quality);
    }

    float AverageQuality()
    {
        float sumQuality = 0f;
        for (int i = 0; i < qualities.Count; i++)
        {
            sumQuality += qualities[i];
        }
        sumQuality = sumQuality / qualities.Count;
        qualities.Clear();
        return sumQuality;
    }
}