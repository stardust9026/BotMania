using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MageDialogueController : MonoBehaviour
{

    [SerializeField] 
    public string firstLine; 
    [SerializeField] 
    public string easyLine; 
    [SerializeField] 
    public string mediumLine;        
    [SerializeField] 
    public string hardLine;        
    [SerializeField] 
    public List<String> successLines, tryAgainLines, freeMixLines;    
   
    

    //private List<String> currLevelData;
    [SerializeField] 
    public TMP_Text currLine;
    private int currLineIndex = 0;

    public GameObject targetColorBox;
    private SpriteRenderer boxColor;

    void Start()
    {
        boxColor = targetColorBox.GetComponent<SpriteRenderer>();
        targetColorBox.SetActive(false);

    }

    public void EasyText(string hex, string color){
        Line(string.Format(easyLine, hex, color));
    }
    
    public void MediumText(Color color, bool hard){
        //set the color box active and to the correct color
        string line = hard? hardLine : mediumLine;
        Line(line, true);
        boxColor.color = color;
        targetColorBox.SetActive(true);
        
    }

    public void Line(string line, bool top=false)
    {
       Debug.Log(line);
       targetColorBox.SetActive(false);
        currLine.text = line;
        //currLine.fontSize = 170;
        
        if (top){
            currLine.alignment = TextAlignmentOptions.Top;
        }
        else{
            currLine.alignment = TextAlignmentOptions.Center;
        }
    }


    // IEnumerator AutoNextLine()
    // {
    //     yield return new WaitForSeconds(timePerLetter * currLevelData[currLineIndex].Length);

    //     currLineIndex++;
    //     Line();
    // }

    public int GetCurrentIndex()
    {
        return currLineIndex;
    }


    // public void UpdateRocketBuild(){
        
    //     //get highest percentage
    //     int highestPercent = mixer.percentages.Max();
        
    //     //balanced builds
    //     if (highestPercent == 33){
    //         dialogue.text = string.Format(rocketBuild, "a very balanced");
    //     }
    //     else if (highestPercent >= 30 && highestPercent < 33){
    //         dialogue.text = string.Format(rocketBuild, "a balanced");
    //         return;
    //     }
    //     else if (highestPercent > 33 && highestPercent <= 40 ){
    //         dialogue.text = string.Format(rocketBuild, "a balanced");
    //         return;
    //     }
        

    //     int highestColor = Array.IndexOf(mixer.percentages, mixer.percentages.Max());

    //     switch(highestColor){
            
    //         //powerful builds(magenta)
    //         case 0:
    //             dialogue.text = string.Format(rocketBuild, "a powerful");
    //             break;

    //         //efficient builds(yellow)
    //         case 1:
    //              dialogue.text = string.Format(rocketBuild, "an efficient");
    //              break;
            
    //         //fast builds (cyan)
    //         case 2:
    //             dialogue.text = string.Format(rocketBuild, "a fast");
    //             break;

    //         }
    //     }

   
   
   }
