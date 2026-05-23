using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ContinueButton : Button
{
    public UnityEvent ContinueMixing;

    public override void SetShift(){
        shift = new Vector3(0, 60f, 0);
    }
    
    protected override void Update(){
        if(gameObject.activeSelf){
            buttonActive = true;
        }
        else{
            buttonActive = false;
        }

    }
    
    
    public override void Select()
    {
        ContinueMixing.Invoke();
    }
    
    public void OnTriggerExit2D(Collider2D collision)
    {
        ButtonUnpress();
    }



}
