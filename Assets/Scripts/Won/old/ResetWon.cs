using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class ResetWon : ResetLevel
{

    public override void ResetBehavior(){
       
        foreach (Transform child in CircuitBehavior.Instance.transform) {
            Destroy(child.gameObject);
        }

        foreach (String s in CircuitBehavior.Instance.connectedElems) {
            CircuitElem elem = CircuitBehavior.Instance.levelElems[s];
            elem.Power(0f);
        }

        CircuitBehavior.Instance.InitConnectedElems();

        CircuitBehavior.Instance.tempShortCircuitTxt.SetActive(false);
    }
}
