using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using static Circuit;

public class SwitchState : Interactable
{
    [SerializeField] WonGameStates toState;
    [SerializeField] Sprite regSprite, completeSprite;
    Animator anim;
    private bool buttonSelected = false;
    private List<Coroutine> CheckHoveringCoroutines = new List<Coroutine>();

    void Start()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
    }

    public override void Deselect()
    {
        // nothing to do
    }

    public override void Hover()
    {
        base.Hover();
        buttonSelected = true;
        if (anim != null)
        {
            anim.SetBool("isPushed", true);
        }
        SoundManager.Instance.PlaySound("ButtonPress");
        //CheckHoveringCoroutines.Add(StartCoroutine(CheckHovering()));

    }

    private void ButtonPressedLocal()
    {
        if (anim != null)
        {
            anim.SetBool("isPushed", true);
        }
        SoundManager.Instance.PlaySound("ButtonPress");
    }

    public override void StopHover()
    {
        base.StopHover();
        if (anim != null)
        {
            anim.SetBool("isPushed", false);
        }
        buttonSelected = false;
        // foreach (Coroutine CheckHoveringCoroutine in CheckHoveringCoroutines)
        // {
        //     StopCoroutine(CheckHoveringCoroutine);
        // }
    }

    public override void Select()
    {
        Circuit.Instance.SwitchState(toState);
        Circuit.Instance.buttonsCompleteLvl.SetActive(false);
        Rocket.Instance.ShowRocket(false);
    }

    public void SpriteComplete(bool on)
    {
        if (completeSprite == null || regSprite == null)
        {
            return;
        }
        transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>().sprite = on ? completeSprite : regSprite;
    }

    IEnumerator CheckHovering()
    {
        yield return new WaitForSeconds(0.5f);
        if (buttonSelected == true)
        {
            ButtonPressedLocal();
        }
    }

}
