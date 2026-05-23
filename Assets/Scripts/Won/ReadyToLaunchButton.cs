using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ReadyToLaunchButton : Interactable
{
    Animator anim;
    private List<Coroutine> CheckHoveringCoroutines = new List<Coroutine>();
    private bool buttonSelected = false;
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
        //Debug.Log("interacting");
        
        Rocket.Instance.ShowRocket(false);
        if (SceneManager.GetActiveScene().buildIndex != 7)
        {
            GameManager.Instance.comingFromGame = true;
        }
        MenuController.Instance.OnMenu();
    }


    IEnumerator CheckHovering()
    {
        yield return new WaitForSeconds(0.5f);
        if (buttonSelected == true)
        {
            ButtonPressedLocal();
        }
    }


    private void ButtonPressedLocal()
    {
        if (anim != null)
        {
            anim.SetBool("isPushed", true);
        }
        SoundManager.Instance.PlaySound("ButtonPress");
    }


}
