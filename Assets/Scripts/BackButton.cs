using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : Interactable
{
    // Start is called before the first frame update

    public override void Select()
    {
        
        Hand.EnableHold(false); 

        // won levels go back to won level select
        if (SceneManager.GetActiveScene().buildIndex == 2
        && (Circuit.Instance.currentState == Circuit.WonGameStates.L1
        || Circuit.Instance.currentState == Circuit.WonGameStates.L2
        || Circuit.Instance.currentState == Circuit.WonGameStates.L3
        || Circuit.Instance.currentState == Circuit.WonGameStates.L4))
        {
            Circuit.Instance.SwitchState(Circuit.WonGameStates.LSelect);
            Circuit.Instance.StopAllCoroutines();
        }
        else if (SceneManager.GetActiveScene().buildIndex == 4)
        {
            GameManager.Instance.ChangeSpriteToPuck(false);
            if (BilGameManager.Instance.currentState == BilGameManager.BilGameStates.Rocket1
            || BilGameManager.Instance.currentState == BilGameManager.BilGameStates.Rocket2
            || BilGameManager.Instance.currentState == BilGameManager.BilGameStates.Rocket3)
            {
                BilGameManager.Instance.SwitchBilState(BilGameManager.BilGameStates.LSelect);
            }
            else
            {
                MenuController.Instance.OnMenu();
            }
        }
        else
        {
            MenuController.Instance.OnMenu();
        }
    }
}
