//using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using TMPro;
using System;


public class Submit : Button
{


    public override void SetShift()
    {
        shift = new Vector3(0, 0.06f, 0);
    }


    public override void Select()
    {
        if (!MageGameManager.Instance.validatingSubmission && 
            MageGameManager.Instance.currentState != MageGameManager.MageGameStates.WAIT){
            MageGameManager.Instance.ValidateSubmission();
        }
        
    }

    public override void OnTriggerExit2D(Collider2D collision)
    {
        ButtonUnpress();
        if(MageGameManager.Instance.currentState != MageGameManager.MageGameStates.WAIT){
            StartCoroutine(MageGameManager.Instance.ResetDialogue());
        }   
     
    }

}


        //------------------------- DEPRECATED ------------------------------------------
        // //if it is Mage's scene the rocket scene that loads should be different
        // if (SceneManager.GetActiveScene().buildIndex == 2){
            
        //     //get fuel mixer to determine which animation to play
        //     FuelMixer mixer = FuelMixer.Instance;

        //     //get highest color -- TODO create a highest percent method to avoid repeat work
        //     //get highest percentage
        //     int highestPercent = mixer.percentages.Max();
            
        //     //balanced builds
        //     // if (highestPercent >= 30 && highestPercent < 40){
        //     //     SceneManager.LoadScene(UnityEngine.Random.Range(4, 7));
        //     // }

            
        //     int highestColor = Array.IndexOf(mixer.percentages, mixer.percentages.Max());

        //     switch(highestColor){
                
        //         //powerful builds(magenta)
        //         case 0:
        //             SceneManager.LoadScene(4);
        //             break;

        //         //efficient builds(yellow)
        //         case 1:
        //             SceneManager.LoadScene(5);
        //             break;
                
        //         //fast builds (cyan)
        //         case 2:
        //             SceneManager.LoadScene(6);
        //             break;

        //         }

        // }


        // else{
        //     SceneManager.LoadScene(4);
        // }