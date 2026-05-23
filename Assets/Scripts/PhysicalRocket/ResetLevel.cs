using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class ResetLevel : Interactable
{

    public override void Deselect()
    {
        // nothing happens
    }

    public override void Select()
    {
        ResetBehavior();
        ResetArduino();
    }

    public abstract void ResetBehavior();

    public void ResetArduino(){
        SerialCommunication.Instance.ResetArduino();
    }
}
