using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BilGameManager;
using static Circuit;

public class SwitchBilState : Interactable
{
    [SerializeField] BilGameStates toState;
    Animator anim;

    private void Start()
    {
        anim = transform.GetComponent<Animator>();
    }

    public override void Deselect()
    {
        // nothing to do
    }

    public override void Hover()
    {
        base.Hover();
        anim.SetBool("isPushed", true);
        SoundManager.Instance.PlaySound("ButtonPress");
    }

    public override void StopHover()
    {
        base.StopHover();
        anim.SetBool("isPushed", false);
    }

    public override void Select()
    {
        BilGameManager.Instance.SwitchBilState(toState);
        if (toState == BilGameStates.LSelect)
        {
            GameManager.Instance.ChangeSpriteToPuck(false);

        }
        else
        {
            GameManager.Instance.ChangeSpriteToPuck(true);
        }
        BilGameManager.Instance.launchButtonOff();
    }

}
