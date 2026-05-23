using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class BackLevelSelect : Button
{
    // Start is called before the first frame update

    public override void SetShift()
    {
        shift = new Vector3(0, 85f, 0);
    }

    public override void Select()
    {
        //Debug.Log("interacting");
        BilGameManager.Instance.SwitchBilState(BilGameManager.BilGameStates.LSelect);
        BilGameManager.Instance.MoveForwardRocket();
        BilGameManager.Instance.launchButtonOff();

    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        ButtonUnpress();
    }
}
