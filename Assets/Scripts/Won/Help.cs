using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Help : Interactable
{
    Animator anim;
    void Start()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
    }

    public override void Deselect()
    {
        StopHover();
    }

    public override void Hover()
    {
        base.Hover();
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
    }

    public override void Select()
    {
        StartCoroutine(Circuit.Instance.dialogueController.HelpText());
    }
}
