using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepPlaying : Interactable
{
    public override void Select()
    {
        GameManager.Instance.KeepPlaying();
    }
 
}
