using UnityEngine;
using System.Linq;
using System;
using System.Collections;
using static Circuit;
using System.Threading;
using UnityEditor.Rendering;

public class MageGameManager : MonoBehaviour
{

    public static MageGameManager Instance { get; private set; }
    
    [SerializeField]   
    public GameObject launchButtonPanel;    
    [SerializeField]   
    public GameObject fuelContainer;    
    [SerializeField]
    public GameObject fuelLight;
    
    //rocket modification
    private GameObject rocket;
    [SerializeField]
    private GameObject rocketPipe;
    private int modelNum;
    
    [SerializeField]
    private GameObject mageDialogue;
    private MageDialogueController dialogueController;

    public enum MageGameStates{
        EASY_MIX,
        MED_MIX,
        HARD_MIX,
        FREE_MIX,
        WAIT
    }
    public MageGameStates currentState;
    public bool validatingSubmission;
    public int levelsCompleted; 
    bool isValid = false;


    //color variables
    int targetLevel; //the level of the rocket which is being affected (0=bottom, 1=middle, 2=top)
    int targetIndex; //index of the target color we are trying to reach in array 
    string targetColor; //name of the target color (for dialogue)
    Color targetVal; //actual target color
    string hex; //for dialogue - hexcode for the target color 

    bool blinking = false;

    GameObject settingsPanel;
    CanvasGroup fadePanel;



    private void Awake()
    {
        if (Instance != null & Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }


    void Start()
    {
        settingsPanel = GameObject.Find("/KinectController/Canvas(For Settings)/Settings").transform.GetChild(0).gameObject;    
        fadePanel = GameObject.Find("/KinectController/Canvas(For Fade Animation)").GetComponent<CanvasGroup>();  
        rocket = GetActiveRocket();
        launchButtonPanel.SetActive(false);   
        Rocket.Instance.ShowRocket(true);        

        dialogueController = mageDialogue.GetComponent<MageDialogueController>();
        currentState = MageGameStates.EASY_MIX;
        levelsCompleted = 0;
        
        //initialize targets
        targetIndex = UnityEngine.Random.Range(0, 3);
        targetColor = ColorTargets.easyTargets.ElementAt(targetIndex).Key;
        targetVal = ColorTargets.easyTargets[targetColor];
        hex = ColorUtility.ToHtmlStringRGBA(targetVal);

        //display the opening mage dialogue 
        dialogueController.Line(dialogueController.firstLine);
        StartCoroutine(DialogueWait(string.Format(dialogueController.easyLine, hex, targetColor)));
        //StartCoroutine(DisplayProgBar());
        

    
    }

    void Update()

    {
        
        if(settingsPanel.activeSelf || fadePanel.alpha >= 0.85f || launchButtonPanel.activeSelf){
            FuelTank.Instance.progressBar.SetActive(false);
        }
        else{
            FuelTank.Instance.progressBar.SetActive(true);  
        }  

        switch (currentState){
            case MageGameStates.EASY_MIX:
                isValid = validateEasy();
                break;
            
            case MageGameStates.MED_MIX:
                isValid = validateMedium();
                break;
           
            case MageGameStates.HARD_MIX:
                isValid = validateMedium();
                break;
            
            case MageGameStates.FREE_MIX:
                isValid = FuelTank.Instance.spriteRend.color != Color.white;
                break;
                
        }      
        
        if (isValid) {
            fuelLight.SetActive(true);     
        } 
        else{
            fuelLight.SetActive(false); 
        }

    }

    private IEnumerator BlinkLight(){
        blinking = true;
        fuelLight.SetActive(true);
        yield return new WaitForSeconds(2f);
        fuelLight.SetActive(false);
        yield return new WaitForSeconds(1f);
        blinking = false;
        

    }

    private IEnumerator DisplayProgBar(){
        yield return new WaitForSeconds(1f);
        FuelTank.Instance.progressBar.SetActive(true);
    }

    private IEnumerator DialogueWait(string newLine){
        yield return new WaitForSeconds(3f);
        dialogueController.Line(newLine);
    }
       
    public void ValidateSubmission(){
        validatingSubmission = true;
        GameManager.Instance.KeepPlaying();
        //bool isValid = false;

        // switch (currentState){
        //     case MageGameStates.EASY_MIX:
        //         isValid = validateEasy();
        //         break;
            
        //     case MageGameStates.MED_MIX:
        //         isValid = validateMedium();
        //         break;
           
        //     case MageGameStates.HARD_MIX:
        //         isValid = validateHard();
        //         break;
        // }

        if(isValid){
            CorrectFuelSubmitted();
        }
        else{
            if (currentState == MageGameStates.FREE_MIX){
                dialogueController.Line(dialogueController.tryAgainLines[dialogueController.tryAgainLines.Count - 1]);
            }
            else{
                int lineNum = UnityEngine.Random.Range(0, dialogueController.tryAgainLines.Count - 2);
                dialogueController.Line(dialogueController.tryAgainLines[lineNum]);
            }

        }

    }
    
    //called by submit button when correct fuel is submitted
    public void CorrectFuelSubmitted(){
        //set state to waiting for player input 
        int lineNum = UnityEngine.Random.Range(0, dialogueController.successLines.Count - 1);
        dialogueController.Line(dialogueController.successLines[lineNum]);
        currentState = MageGameStates.WAIT;
        levelsCompleted++;
        StartCoroutine(EmptyFuelTank()); 

    }

    //called by continue button when the player chooses to keep mixing 
    public void ContinueMixing(){   
        
        //update level based on num  completed
        if (levelsCompleted == 1){
            currentState = MageGameStates.MED_MIX;
        }
        else if (levelsCompleted == 2){
            currentState = MageGameStates.HARD_MIX;
        }
        else{
            currentState = MageGameStates.FREE_MIX;
        }

        GenerateNewTargets(currentState);
        ResetFuelTank();
        
    }

    
    public void ResetFuelTank(){
        FuelTank.Instance.totalParts = 0;
        FuelTank.Instance.colors = new int[] {0, 0, 0};
        FuelTank.Instance.percentages = new int[] {0, 0, 0};
        FuelTank.Instance.firstColor = true;
        Transform pbar = FuelTank.Instance.progressBar.transform;

        for (int i = 0; i < 4; i++){
            if (i < 2){
                pbar.GetChild(i).gameObject.transform.localScale = Vector3.one;
            }
            else{
                pbar.GetChild(i).gameObject.transform.localScale = new Vector3(1, 1.65f, 1);
            }
            
        }
    }
    
    public void GenerateNewTargets(MageGameStates state){
        int newIndex = targetIndex;
        validatingSubmission = false;
        
        if (state == MageGameStates.EASY_MIX){    
            while (newIndex == targetIndex){
                newIndex = UnityEngine.Random.Range(0, 3);
            }

            targetIndex = newIndex;
            targetColor = ColorTargets.easyTargets.ElementAt(targetIndex).Key;
            targetVal = ColorTargets.easyTargets[targetColor];
            hex = ColorUtility.ToHtmlStringRGBA(targetVal);

            dialogueController.EasyText(hex, targetColor);
        }

        else if (state == MageGameStates.MED_MIX){
            Debug.Log("medium diff");
            while (newIndex == targetIndex){
                newIndex = UnityEngine.Random.Range(0, ColorTargets.mediumTargets.Count - 1);
            } 
            targetIndex = newIndex;
            targetVal = ColorTargets.mediumTargets[targetIndex];

            dialogueController.MediumText(targetVal, false);
        }

        else if (state == MageGameStates.HARD_MIX){
            Debug.Log("hard diff");
            while (newIndex == targetIndex){
                newIndex = UnityEngine.Random.Range(0, ColorTargets.hardTargets.Count - 1);
            } 
            targetIndex = newIndex;
            targetVal = ColorTargets.hardTargets[targetIndex];
            dialogueController.MediumText(targetVal, true);    
        }

        else if (state == MageGameStates.FREE_MIX){
            //"You're a pro at this! This time you can make any fuel you want"
            if(levelsCompleted == 3){
                dialogueController.Line(dialogueController.freeMixLines[0]);
            }
            else{
                dialogueController.Line(dialogueController.freeMixLines[1]);
            }
            
        }


        //update which rocket section is being modified
        if (targetLevel < 2){
            targetLevel ++; 
        }
        else{
            targetLevel = 0;
        }  

        StartCoroutine(RefillFuelTank());

    }

    public bool validateEasy(){
        //get current fuel tank color
        Color currentColor = FuelTank.Instance.spriteRend.color;

        if (targetIndex == 0){
            return IsShadeOfGreen((int)(currentColor.r * 255f), (int)(currentColor.g * 255f), (int)(currentColor.b * 255f));
        }
        // else if (targetIndex == 1){
        //     return IsShadeOfPurple((int)(currentColor.r * 255f), (int)(currentColor.g * 255f), (int)(currentColor.b * 255f));
        // }
        // else if (targetIndex == 2){
        //     return IsShadeOfOrange((int)(currentColor.r * 255f), (int)(currentColor.g * 255f), (int)(currentColor.b * 255f));
        // }
        
        //calculate the distance between this and the target color
        double distance = Math.Sqrt(
            Math.Pow((double)((currentColor.r * 255f) - (targetVal.r *255f)), 2) + 
            Math.Pow((double)((currentColor.g * 255f) - (targetVal.g *255f)), 2) + 
            Math.Pow((double)((currentColor.b * 255f) - (targetVal.b *255f)), 2) 

        );

        //Debug.Log("Distance: " + distance);
        if (distance < ColorTargets.variance[targetIndex] || (distance - ColorTargets.variance[targetIndex] < 1)){
            return true;
        }
        
        return false;
    }    

    public static bool IsShadeOfGreen(int r, int g, int b, int threshold = 20)
    {
        // Validate input range
        if (r < 0 || r > 255 || g < 0 || g > 255 || b < 0 || b > 255)
        {
            throw new ArgumentOutOfRangeException("RGB values must be between 0 and 255.");
        }

        int diff = g - Math.Max(r, b);
        //Debug.Log("Difference: " + diff);
        // Green should be dominant over both red and blue
        return g - Math.Max(r, b) > threshold;
    }

    public static bool IsShadeOfPurple(int r, int g, int b, int rbDiffMax = 40, int greenMax = 80, int minBlue = 100)
    {
        // Validate input range
        if (r < 0 || r > 255 || g < 0 || g > 255 || b < 0 || b > 255)
        {
            throw new ArgumentOutOfRangeException("RGB values must be between 0 and 255.");
        }

        int redBlueDiff = Math.Abs(r - b);
        bool redBlueClose = redBlueDiff <= rbDiffMax;
        bool redNotDominant = r < 230;

        bool greenLow = g < greenMax;
        bool blueNotTooLow = b >= minBlue;
        bool blueNotMuchLessThanRed = b >= r - 20; // Avoid reddish-pinks

        return redBlueClose && greenLow && blueNotTooLow && blueNotMuchLessThanRed && redNotDominant;
    }

    public static bool IsShadeOfOrange(int r, int g, int b)
    {
        // Validate input
        if (r < 0 || r > 255 || g < 0 || g > 255 || b < 0 || b > 255)
        {
            throw new ArgumentOutOfRangeException("RGB values must be between 0 and 255.");
        }

        // Basic rules for orange:
        // - Red is high
        // - Green is moderate
        // - Blue is low
        // - Green is not too far below red (to avoid being red)
        // - Blue is much lower than both red and green

        bool redIsDominant = r > 200;
        bool greenIsModerate = g >= 100 && g <= 180;
        bool blueIsLow = b < 100;
        bool redGreenGapReasonable = r - g < 100;

        return redIsDominant && greenIsModerate && blueIsLow && redGreenGapReasonable;
    }

    
    public bool validateMedium(){
        float colorEpsilon = 0.12f;
        Color colorDiff = FuelTank.Instance.spriteRend.color - targetVal;
        colorDiff.r = Mathf.Abs(colorDiff.r);
        colorDiff.g = Mathf.Abs(colorDiff.g);
        colorDiff.b = Mathf.Abs(colorDiff.b);
        //Debug.Log("r: " + colorDiff.r + " g: " + colorDiff.g + " b: " + colorDiff.b);
        return colorDiff.r<colorEpsilon && colorDiff.g<colorEpsilon && colorDiff.b<colorEpsilon;
    }
    
    // public bool validateHard(){
    //     int variance = 10;
    //     int magenta = FuelTank.Instance.percentages[0];     
    //     int cyan = FuelTank.Instance.percentages[1];
    //     int yellow = FuelTank.Instance.percentages[2];

    //     magenta = Math.Abs(magenta - targetPercent[0]);
    //     cyan = Math.Abs(cyan - targetPercent[1]);
    //     yellow = Math.Abs(yellow - targetPercent[2]);
    //     return magenta < variance && cyan < variance && yellow < variance;
    // }
    
    private IEnumerator EmptyFuelTank(){       
        SoundManager.Instance.PlaySound("Drain");
        while (fuelContainer.transform.localScale.y > 0){
            fuelContainer.transform.localScale -= new Vector3(0f, 0.08f, 0);
            yield return new WaitForSeconds(0.05f);
        }            
        yield return new WaitForSeconds(1f);
        //when the fuel is empty change the color of the rocket 
        UpdateRocket(FuelTank.Instance.spriteRend.color);
        yield return new WaitForSeconds(1f);
        StartCoroutine(DisplayLaunchButton());
        
    }
    
    private IEnumerator RefillFuelTank(){
        launchButtonPanel.SetActive(false);
        //FuelTank.Instance.progressBar.SetActive(true);
        yield return new WaitForSeconds(0.1f);

        FuelTank.Instance.spriteRend.color = Color.white;
        //while fuel container y value is < 1.8 
        SoundManager.Instance.PlaySound("Refill");
        while (fuelContainer.transform.localScale.y  < 1.8){
            fuelContainer.transform.localScale += new Vector3(0f, 0.1f, 0);
            yield return new WaitForSeconds(0.05f);           
        }

    }
 
    private IEnumerator DisplayLaunchButton(){
        yield return new WaitForSeconds(1.3f);
        launchButtonPanel.SetActive(true);
        //FuelTank.Instance.progressBar.SetActive(false);

    }

    public IEnumerator ResetDialogue(){
        validatingSubmission = false;
        yield return new WaitForSeconds(1f);
        if (currentState == MageGameStates.EASY_MIX){
            dialogueController.EasyText(hex, targetColor);
        }  
        else if (currentState == MageGameStates.MED_MIX){
            dialogueController.MediumText(targetVal, false);
        }
        else if (currentState == MageGameStates.HARD_MIX){
            dialogueController.MediumText(targetVal, true);
        }
        else if (currentState == MageGameStates.FREE_MIX){
            if(levelsCompleted == 3){
                dialogueController.Line(dialogueController.freeMixLines[0]);
            }
            else{
                dialogueController.Line(dialogueController.freeMixLines[1]);
            }
        }  
        // else if (currentState == MageGameStates.HARD_MIX){
        //     dialogueController.HardText(targetPercent[0].ToString(), targetPercent[1].ToString(), targetPercent[2].ToString());
        // }  
    }


//--------------------------------------- ROCKET FUNCTIONS ----------------------------------------------
    //called when correct fuel is submitted 
    public void UpdateRocket(Color color){
        SoundManager.Instance.PlaySound("LevelComplete");
        // MeshRenderer rocketMesh = rocket.gameObject.GetComponent<MeshRenderer>();
        //Debug.Log("target level: "+ targetLevel);

        Rocket.Instance.ChangeRocketColor(targetLevel, color);

        // if(targetLevel == 0){
            
        //     Debug.Log("changing bottom");
        //     if (modelNum == 0){
        //         rocketMesh.materials[9].color = color;
        //     }
        //     else if (modelNum == 1){
        //         rocketMesh.materials[0].color = color;
        //     }
        //     else if (modelNum == 2){
        //         rocketMesh.materials[3].color = color;
        //     }
            
        // }
        // else if(targetLevel == 1){
        //     Debug.Log("changing middle");

        //     if (modelNum == 0){
        //         rocketMesh.materials[11].color = color;
        //     }
        //     else if (modelNum == 1){
        //         rocketMesh.materials[1].color = color;
        //     }
        //     else if (modelNum == 2){
        //         rocketMesh.materials[4].color = color;
        //     }
        // }
        // if(targetLevel == 2){
        //     Debug.Log("changing top");

        //     if (modelNum == 0){
        //         rocketMesh.materials[8].color = color;
        //     }
        //     else if (modelNum == 1){
        //         rocketMesh.materials[3].color = color;
        //     }
        //     else if (modelNum == 2){
        //         rocketMesh.materials[0].color = color;
        //     }
        // }


        //update rocket stats
        if ( Rocket.Instance.efficiency < 3){
            Rocket.Instance.SetEfficiency(levelsCompleted);
        }

        //set color on physical rocket
        SerialCommunication.Instance.SetLED(
            FuelTank.Instance.spriteRend.color.r,
            FuelTank.Instance.spriteRend.color.g,
            FuelTank.Instance.spriteRend.color.b
        );
        
        

    }

    public GameObject GetActiveRocket(){

        for (int i=0; i < Rocket.Instance.transform.childCount; i++){
            Transform child = Rocket.Instance.transform.GetChild(i);
            if (child.gameObject.activeSelf == true){
                modelNum = i;
                if (modelNum == 0){
                    Rocket.Instance.transform.position = new Vector3(-952,-126,-564);
                }
                else if (modelNum == 1){
                    Rocket.Instance.transform.position = new Vector3(-918,-192,-307);
                }
                else if (modelNum == 2){
                    Rocket.Instance.transform.position = new Vector3(-965,-70,-99);
                }
                if (modelNum == 3){
                    Rocket.Instance.transform.position = new Vector3(-978,-132,-215);
                }
                return child.gameObject;
            }
        }


        return null;
    }




}
