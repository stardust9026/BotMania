using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : Interactable
{
    [SerializeField] private GameObject bilCircle, wonCircle, mageCircle, gameObjs;
    private SpriteRenderer spriteRend;
    private GameObject startTxt;

    public override void Select()
    {
        TriggerStart(true);
    }

    void Start()
    {
        spriteRend = GetComponent<SpriteRenderer>();
        startTxt = transform.GetChild(0).gameObject;
        
        TriggerStart(GameManager.Instance.gameStarted);
    }

    public void TriggerStart(bool on)
    {
        bilCircle.SetActive(on);
        wonCircle.SetActive(on);
        mageCircle.SetActive(on);
        gameObjs.SetActive(on);

        spriteRend.enabled = !on;
        startTxt.SetActive(!on);
        if (on)
        {
            gameObject.tag = "Untagged";
        }
        else
        {
            gameObject.tag = "Interactable";
        }

        GameManager.Instance.gameStarted = on;
    }

}
