using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartManager : MonoBehaviour
{
    public static StartManager Instance { get; private set; }
    [SerializeField] SwitchScene won, mage, bil;
    [SerializeField] GameObject wonDialogue, mageDialogue, bilDialogue;

    private void Awake()
    {
        if (Instance != null & Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        
    }

    public void SelectBot(String bot)
    {
        if (bot == "WON") // TODO probably some way to make this cleaner
        {  
            won.PlayAnim(true);
            mage.PlayAnim(false);
            bil.PlayAnim(false);

            wonDialogue.SetActive(true);
            mageDialogue.SetActive(false);
            bilDialogue.SetActive(false);
        }
        else if (bot == "MAGE")
        {
            won.PlayAnim(false);
            mage.PlayAnim(true);
            bil.PlayAnim(false);

            wonDialogue.SetActive(false);
            mageDialogue.SetActive(true);
            bilDialogue.SetActive(false);
        }
        else if (bot == "BIL")
        {
            won.PlayAnim(false);
            mage.PlayAnim(false);
            bil.PlayAnim(true);

            wonDialogue.SetActive(false);
            mageDialogue.SetActive(false);
            bilDialogue.SetActive(true);
        }
        else // nothing selected
        {
            won.StopAnim();
            mage.StopAnim();
            bil.StopAnim();

            wonDialogue.SetActive(false);
            mageDialogue.SetActive(false);
            bilDialogue.SetActive(false);
        }
    }

}
