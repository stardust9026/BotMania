using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using System;

public class Button : Interactable
{
    protected Vector3 shift;
    protected Vector3 initialPos;
    protected bool buttonActive = true;
    private bool buttonSelected = false;
    private List<Coroutine> CheckHoveringCoroutines = new List<Coroutine>();

    protected virtual void Start()
    {
        initialPos = transform.localPosition;
        SetShift();
    }

    protected virtual void Update()
    {
        if (MageGameManager.Instance != null && (MageGameManager.Instance.currentState == MageGameManager.MageGameStates.WAIT))
        {
            buttonActive = false;
        }
        else if (!buttonActive)
        {
            buttonActive = true;
        }
    }


    public virtual void SetShift()
    {
        shift = Vector3.one;
    }


    public override void Select()
    {
        // do nothing
    }

    public override void Deselect()
    {
        ButtonUnpress();
    }


    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        ButtonPress();
        buttonSelected = true;
        //CheckHoveringCoroutines.Add(StartCoroutine(CheckHovering()));
    }

    public virtual void OnTriggerExit2D(Collider2D collision)
    {
        ButtonUnpress();
        buttonSelected = false;
        // foreach (Coroutine CheckHoveringCoroutine in CheckHoveringCoroutines)
        // {
        //     StopCoroutine(CheckHoveringCoroutine);
        // }
    }

    public void ButtonPress()
    {
        if (buttonActive)
        {
            SoundManager.Instance.PlaySound("ButtonPress");
            transform.localPosition -= shift;
            gameObject.GetComponent<BoxCollider2D>().offset = shift;
        }

    }

    public void ButtonUnpress()
    {
        transform.localPosition = initialPos;
        gameObject.GetComponent<BoxCollider2D>().offset = Vector3.zero;
    }

    IEnumerator CheckHovering()
    {
        yield return new WaitForSeconds(0.5f);
        if (buttonSelected == true)
        {
            ButtonPress();
        }
    }

}
