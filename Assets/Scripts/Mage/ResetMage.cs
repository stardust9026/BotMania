using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class ResetMage : ResetLevel
{
    public GameObject fuel;
    public FuelMixer mixer;
    public UnityEvent OnReset;

    public void Start()
    {
        mixer = FuelMixer.Instance;
    }

    public override void ResetBehavior(){

       //reset fuel color 
       fuel.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
       if (fuel.transform.childCount > 0){
        Destroy(fuel.transform.GetChild(0).gameObject);
       }
    
       //reset percentage text
    //    mixer.powerStat.text = "Power: 0%";
    //    mixer.efficientStat.text = "Efficiency: 0%";
    //    mixer.speedStat.text = "Speed: 0%";

       //reset actual values
       mixer.totalParts = 0;
       for (int i = 0; i < 3; i ++){
        mixer.colors[i] = 0;
        mixer.percentages[i] = 0;
       }

       //empty sink
       mixer.firstColor = -1;
       mixer.sinkFull = false;
       mixer.sinkFilling = false;

        OnReset.Invoke();


    }
}
