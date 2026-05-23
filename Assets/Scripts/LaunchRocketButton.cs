using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchRocketButton : Button
{

    public override void SetShift()
    {
         shift = new Vector3(0f, 60f, 0);
    }

    protected override void Update()
    {
        if(gameObject.activeSelf){
            buttonActive = true;
        }
        else{
            buttonActive = false;
        }
    }

    public override void Select()
    {
        //Debug.Log("interacting");
        GameManager.Instance.comingFromGame = true;
        Hand.EnableHold(false);
        Rocket.Instance.ShowRocket(false);
        MenuController.Instance.OnMenu();
    }

}
