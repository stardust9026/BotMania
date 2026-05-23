using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Circuit;

public class WonDialogue : MonoBehaviour
{
    // "specialLines" contains short circuit text (0) and corresponding level help text

    // "lvl_Lines" auto-play, except last line will show up when level is completed
    [SerializeField] List<String> specialLines, lvlSLines, lvl0ALines, lvl0BLines, lvl1Lines, lvl2Lines, lvl3Lines, lvl4Lines;
    [SerializeField] float timePerLetter = 0.05f;
    public bool shortCircuitTxtActive = false, maxConnectionsTextActive = false;
    private bool helpTxtActive = false;
    private List<String> currLevelData;
    private TMP_Text currLine;

    private int currLineIndex = 0;
    private bool beatCurrLevel = false;

    public enum WonderBots
    {
        Won,
        Mage,
        Bil
    }

    public WonderBots bots;

    void Start()
    {
        currLine = GetComponent<TMP_Text>();
        if (bots.Equals(WonderBots.Won))
        {
            NewLevel(WonGameStates.L0A);

        }
        if (bots.Equals(WonderBots.Bil))
        {
            NewLevel(WonGameStates.LSelect);
        }
    }

    // void Update()
    // {
    //  Debug.Log(currLineIndex);   
    // }

    public void NewLevel(WonGameStates newState)
    {
        Debug.Log("new level: " + newState);
        switch (newState)
        {
            case WonGameStates.LSelect:
                currLevelData = lvlSLines;
                break;
            case WonGameStates.L0A:
                currLevelData = lvl0ALines;
                break;
            case WonGameStates.L0B:
                currLevelData = lvl0BLines;
                break;
            case WonGameStates.L1:
                currLevelData = lvl1Lines;
                break;
            case WonGameStates.L2:
                currLevelData = lvl2Lines;
                break;
            case WonGameStates.L3:
                currLevelData = lvl3Lines;
                break;
            case WonGameStates.L4:
                currLevelData = lvl4Lines;
                break;
        }
        currLineIndex = 0;

        if (newState == WonGameStates.LSelect)
        {
            currLine.text = currLevelData[currLineIndex];
        }
        else
        {
            Line();
        }

    }

    void Line()
    {
        if (currLineIndex < currLevelData.Count - 1)
        {
            currLine.text = currLevelData[currLineIndex];
        }
        if (currLineIndex + 2 < currLevelData.Count)
        {
            StartCoroutine("AutoNextLine");
        }
    }


    IEnumerator AutoNextLine()
    {
        yield return new WaitForSeconds(timePerLetter * currLevelData[currLineIndex].Length);

        if (shortCircuitTxtActive || helpTxtActive)
        {
            yield break;
        }
        currLineIndex++;
        Line();
    }

    public int GetCurrentIndex()
    {
        return currLineIndex;
    }

    public void ShortCircuitText(bool on)
    {
        if (beatCurrLevel || maxConnectionsTextActive)
        {
            return;
        }
        shortCircuitTxtActive = on;
        if (on)
        {
            currLine.text = specialLines[0];
        }
        else
        {
            Line();
        }

        if (Circuit.Instance.currentState == WonGameStates.L0B)
        {
            StartCoroutine("SpecialL02Dialogue");
        }
    }

    public void MaxConnectionsText(bool on)
    {
        Debug.Log("max connections " + on);
        if (beatCurrLevel)
        {
            return;
        }
        maxConnectionsTextActive = on;
        if (on)
        {
            currLine.text = specialLines[5];
        }
        else
        {
            Line();
        }
    }

    IEnumerator SpecialL02Dialogue()
    {
        yield return new WaitForSeconds(4.5f);
        currLine.text = currLevelData[0];
    }

    public void BeatLevelText()
    {
        StopCoroutine("AutoNextLine");
        currLine.text = currLevelData[currLevelData.Count - 1];
    }

    public IEnumerator HelpText()
    {
        helpTxtActive = true;
        switch (Circuit.Instance.currentState)
        {
            case WonGameStates.L1:
                currLine.text = specialLines[1];
                break;
            case WonGameStates.L2:
                currLine.text = specialLines[2];
                break;
            case WonGameStates.L3:
                currLine.text = specialLines[3];
                break;
            case WonGameStates.L4:
                currLine.text = specialLines[4];
                break;
        }
        yield return new WaitForSeconds(6f);
        helpTxtActive = false;
        // return back to OG dialogue
        if (shortCircuitTxtActive)
        {
            currLine.text = specialLines[0];
        }
        else
        {
            Line();
        }
    }
}