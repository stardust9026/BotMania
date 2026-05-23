using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchRocket : Interactable
{
    Animator anim;
    [SerializeField] Countdown countdown;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public override void Hover()
    {
        base.Hover();
        countdown.StartCount();
        if (Hand.enableBlock)
        {
            Hand.SetBlock(true);
        }
        Rocket.Instance.Shake(true);
        Rocket.Instance.StartSmoke();
    }

    public override void StopHover()
    {
        base.StopHover();

        countdown.StopCount();
        if (Hand.enableBlock)
        {
            Hand.SetBlock(false);
        }
        Rocket.Instance.Shake(false);
        Rocket.Instance.DestroySmoke();
    }

    public override void Select()
    {
        if (handSelecting != null)
        {
            handSelecting.OnTriggerExit2D(this.GetComponent<Collider2D>());
        }
        gameObject.tag = "Untagged";
        if (Hand.enableBlock)
        {
            Hand.SetBlock(false);
        }
        SoundManager.Instance.PlaySound("BlastOff");
        StartCoroutine(Rocket.Instance.LaunchPower());
    }

}
