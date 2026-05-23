using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleButton : Interactable
{
    public int id; // 0 for left, 1 for right
    [SerializeField] IdleStart idleStart;
    private Animator anim;

    void Start()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
    }

    public override void Select()
    {
        anim.SetBool("isLocked", true);
        gameObject.tag = "Untagged";
        transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color32(81, 81, 81, 255);
        idleStart.PushButton(id);
    }

    public override void Hover()
    {
        base.Hover();
        anim.SetBool("isPushed", true);
    }

    public override void StopHover()
    {
        base.StopHover();
        anim.SetBool("isPushed", false);
    }

    public void ResetButton()
    {
        anim.SetBool("isLocked", false);
        transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);
        gameObject.tag = "Interactable";
    }
}
