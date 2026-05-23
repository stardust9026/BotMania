using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using TMPro;
using Unity.Properties;
using UnityEditor.Rendering;
// using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Events;

public class FuelMixer : Interactable
{
    
    public static FuelMixer Instance {get; private set; }
    GameObject addedFuel;
    
    //sprites of mixers
    SpriteRenderer spriteRend;
    SpriteRenderer addedFuelSprite;

    //set a list of initial target colors
    public int currentHue;
    string[] targetColors = {"green", "purple", "orange"};
    int targetIndex = 0;
    Dictionary<string, int[]> targetHues;

    //tracking stats
    // public TMP_Text powerStat;
    // public TMP_Text efficientStat;
    // public TMP_Text speedStat;
    // public TMP_Text addedPower;
    // public TMP_Text addedSpeed;
    // public TMP_Text addedEfficient;
    public TMP_Text mageDialogue;

    public int totalParts = 0;
    int[] addedColors = {0, 0, 0};
    public int[] colors = {0, 0, 0}; // [left color, middle color, right color]
    public int[] percentages = {0, 0, 0};

    //hand detection - I thought c# was hashmap only, i didn't know they had dictionariesss
    private Hashtable detectedHands; // [{hand: prevPos, curPos}
    public float minDiff = 10; //set minDiff to ignore tiny movements/shakiness
    // private Hand leftHand;
    // private Vector3 prevPosL;
    // private Vector3 curPosL;
    // private Hand rightHand;
    // private Vector3 prevPosR;
    // private Vector3 curPosR;

    //don't require mixing when the sink is not full
    public bool sinkFilling = false;
    public bool sinkFull = false;
    public int firstColor = -1;

    [SerializeField]
    private GameObject launchButtonPanel;


    public UnityEvent OnFuelUpdate;
    
    private void Awake()
    {
        if (Instance != null & Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    void Start()
    {
        launchButtonPanel.SetActive(false);
        spriteRend = GetComponent<SpriteRenderer>(); // will probably need to change implementation slightly for real asset
        detectedHands = new Hashtable();
        targetHues = new Dictionary<string, int[]>();
        targetHues.Add("green", new int[] {86, 130});
        targetHues.Add("orange", new int[] {86, 130});

    }

    public override void Select()

    {
        // //check if selecting hand is not already in the hash table
        // //i wasn't aware that you can't find objects by Id :D so we're using the GameObject as the key ig
        // if (!detectedHands.ContainsKey(handSelecting)){

        //     //initialize previous position as pos inf and set current position of hand
        //     Vector3[] handPositions = {Vector3.positiveInfinity, handSelecting.transform.position};
        //     detectedHands.Add(handSelecting, handPositions);

        // }
        
        // //this implementation only works for single player
        // // //if this is the first time select is being called, set the hands
        // // if(!leftHand || !rightHand){
        // //     leftHand = GameObject.Find("LHandMarker").GetComponent<Hand>();
        // //     rightHand = GameObject.Find("RHandMarker").GetComponent<Hand>();
        // // }
        // // bool isMoving = false;
        
        // // //check which hand has been detected first 
        // // if(leftHand.isSelected){
        // //     isMoving = HandIsMoving(ref prevPosL, ref curPosL, leftHand);
        // // }
        // // else if (rightHand.isSelected){
        // //     isMoving = HandIsMoving(ref prevPosR, ref curPosR, rightHand);
        // // }


        // //check if selected hands is moving 
        // if (sinkFull && HandIsMoving()){

        //     if(addedFuel && addedFuel.transform.localScale.x < 1){
        //         addedFuel.transform.localScale += new Vector3(0.01f, 0.01f);
        //     }
        //     else if (addedFuel){
        //         UpdateFuel();
        //     }
        // }

    }

    public override void Deselect()
    {


    }


    public void Mix(Color addedColor, int index) {

        //will add more complex behavior for determing where the added sprite should go
        //maybe yFuel, bFuel, mFuel? instead of added fuel
        
        // addedFuel = transform.GetChild(index).gameObject;
        // addedFuelSprite = addedFuel.GetComponent<SpriteRenderer>();
        
        // //transform.childCount < 1)
        // if (!addedFuel.activeSelf){
        //     //create mixing sprite 
        //     // addedFuel = transform.GetChild(index).gameObject;
        //     // Debug.Log(addedFuel.gameObject.name);
        //     //addedFuel.SetActive(false);
        //     //addedFuel.tag = "Untagged";
        //     //addedFuel.transform.parent = transform;
        //     //addedFuel.transform.localPosition = Vector3.zero;
        //     //addedFuel.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        //     //addedFuelSprite = addedFuel.GetComponent<SpriteRenderer>();
        //     //StartCoroutine(CreateSprite());
                    
        // }
       
        //if this is the first time adding a color they will not be required to mix
        if (!sinkFull){
            spriteRend.color = Color.Lerp(spriteRend.color, addedColor, 0.5f);
            sinkFull = true;
        }
        else{
            spriteRend.color = Color.Lerp(spriteRend.color, addedColor, 0.03f);
        }
        
        //increase color at index 
        colors[index] += 1;
        addedColors[index] += 1;
        totalParts += 1;

        // switch (index){
        //     case 0:
        //         addedPower.text = $"{addedColors[0]}";
        //         break;
        //     case 1:
        //         addedEfficient.text = $"{addedColors[1]}";
        //         break;
        //     case 2:
        //         addedSpeed.text = $"{addedColors[2]}";
        //         break;
        // }

        for (int i = 0; i < 3; i++ ){
            float percent = (float)colors[i] / (float)totalParts;      
            percentages[i] = (int)Math.Round(percent*100);
            
        }

        

        //set target color ranges for each color
        //{"green": [r_value, g_value, b_value]}
        float hue;
        float saturation;
        float brightness;
        Color.RGBToHSV(spriteRend.color, out hue, out saturation, out brightness);
        string targetColor = targetColors[targetIndex];
        Debug.Log("current hue: " + hue * 255);

        //check if hue is in the accpeted range
        if (hue * 255 > targetHues[targetColor][0] && hue * 255 < targetHues[targetColor][1]){
            
            //mage text updates good job!
            mageDialogue.text = "Good Job!";
            StartCoroutine(DisplayLaunchButton());
            
            // int r = (int)spriteRend.color.r * 255;
            // int g = (int)spriteRend.color.g * 255;
            // int b = (int)spriteRend.color.b * 255;

            //update color on the physical rocket -- can do cute little animations
            SerialCommunication.Instance.SetLED(spriteRend.color.r, spriteRend.color.g, spriteRend.color.b);

            //spawn continue game buttons 

            //future levels -> color resets to 0, new target color is given, range is less forgiving 
        }
            




        
        
        
        //---------- DEPRECATED --------------------
        // powerStat.text = $"Power: {percentages[0]}%";
        // efficientStat.text = $"Efficiency: {percentages[1]}%";
        // speedStat.text = $"Speed: {percentages[2]}%";
        // addedColors = new int[] {0, 0, 0};
        // addedPower.text = addedEfficient.text  = addedSpeed.text = "0";

        //Debug.Log(sinkFilling + " " + sinkFull);
        // if(!sinkFilling && !sinkFull){
        //     //when this is done, update fuel stats
        //     Debug.Log("filling sink"); 
        //     sinkFilling = true;   
        //     StartCoroutine(FillSink());
            
        // }
  
    }

    // private IEnumerator CreateSprite(){
    //     yield return new WaitForSeconds(0.5f);
    //     addedFuel.SetActive(true);
    //     //create mixing sprite 



    // }

    // private IEnumerator FillSink(){
    //     //automatically grow added fuel sprite the first time fuel is added 
    //     while(addedFuel && addedFuel.transform.localScale.x < 1){
    //         //Debug.Log("sink is filling");
    //         addedFuel.transform.localScale += new Vector3(0.01f, 0.01f);
    //         yield return new WaitForSeconds(0.05f);
    //         }

    //     sinkFull = true;
    //     UpdateFuel(); 

    // }

    private IEnumerator DisplayLaunchButton(){
        yield return new WaitForSeconds(1.5f);
        launchButtonPanel.SetActive(true);

    }

    public void UpdateFuel(){        
        // StartManager.lastSelect = 0f;
        spriteRend.color = addedFuelSprite.color;
        Destroy(addedFuel);
        OnFuelUpdate.Invoke();
        SerialCommunication.Instance.SetLED(spriteRend.color.r, spriteRend.color.g, spriteRend.color.b);
    }


    private bool HandIsMoving(){
        Vector3[] handPositions = (Vector3[])detectedHands[handSelecting];
        Vector3 prevPos = handPositions[0];
        Vector3 curPos = handPositions[1];
        bool isMoving = false;

        //if this is not the first time they've touched the mixer, check if the hand has moved since last check
        if (prevPos != Vector3.positiveInfinity){
            
            //get abs val difference in movement
            Vector3 diff = new Vector3(Mathf.Abs(curPos.x - prevPos.x), Mathf.Abs(curPos.y - prevPos.y)); 
            if (diff.x > minDiff || diff.y > minDiff){
                isMoving = true;
            }
            
        }

        //update previous and new current positions
        handPositions[0] = curPos;
        handPositions[1] = handSelecting.transform.position;
        detectedHands[handSelecting] = handPositions;
                 
        return isMoving;

    }


}

