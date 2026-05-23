using System;
using System.Collections;
using UnityEngine;

public class FuelTank : MonoBehaviour
{
    
    public static FuelTank Instance {get; private set; }

    [SerializeField] 
    public GameObject progressBar;
    
    //sprites of mixers
    public SpriteRenderer spriteRend;

    public int totalParts = 0;
    public int maxValue = 100;
    public int[] colors = {0, 0, 0}; // [magenta (0), cyan(1), yellow(2)]
    public int[] percentages = {0, 0, 0};
    public int[] cooldowns = {1, 1, 1};
    float[] barSizes = {0, 0, 0};
    public bool firstColor = true;


    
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
        spriteRend = GetComponent<SpriteRenderer>(); // will probably need to change implementation slightly for real asset
        //get progress bars from children
    }

    void Update()
    {
        if(!firstColor){
            SetBarSizes(barSizes[0], barSizes[1], barSizes[2]);
        }
        
    }


    public void Mix(Color addedColor, int index) {
        int increase = 1;
        cooldowns[index]--;
        Debug.Log("cooldown: " + cooldowns[index]);

        if (firstColor){
           spriteRend.color = Color.Lerp(spriteRend.color, addedColor, 0.5f); 
           firstColor = false;
           increase = 20;
        }
        else{
            spriteRend.color = Color.Lerp(spriteRend.color, addedColor, 0.03f);
        }

        //increase color at index 
        if (cooldowns[index] < 1 && colors[index] < maxValue){
            colors[index] += increase;
            totalParts += increase;
            cooldowns[index] = 10;
        }

    
        for (int i = 0; i < 3; i++ ){
            float percent = (float)colors[i] / (float)totalParts;      
            percentages[i] = (int)Math.Round(percent*100);
            //update bar length to match
            barSizes[i] = MapPercentToBar(percentages[i]);           
        }


    }

    private void SetBarSizes(float mtarget, float ctarget, float ytarget){
        Vector3 rate = new Vector3(0, 0.1f, 0); 

        // if(mtarget < 0.5){
        //     mtarget = 0;
        // }
        // if(ctarget < 0.5){
        //     ctarget = 0;
        // }
        // if(ytarget < 0.5){
        //     ytarget = 0;
        // }

        Transform mbar = progressBar.transform.GetChild(0);
        Transform cbar = progressBar.transform.GetChild(1);
        Transform ybarR = progressBar.transform.GetChild(2);
        Transform ybarL = progressBar.transform.GetChild(3);

        //determine if each bar is growing or shrinking
        Debug.Log("magenta bar size" + mtarget);
        Debug.Log("cyan bar size" + ctarget);
        Debug.Log("yellow bar size" + ytarget);
        
        mbar.localScale = new Vector3(mbar.localScale.x, (float) mtarget, mbar.localScale.z); 
        cbar.localScale = new Vector3(cbar.localScale.x, (float) ctarget, cbar.localScale.z); 

        if (mbar.localScale.y > 1){
            if(cbar.localScale.y < 1.6){
                ybarR.localScale = new Vector3(ybarR.localScale.x, (float) ytarget + ctarget, ybarR.localScale.z);
            }
            else{
                ybarR.localScale = new Vector3(ybarR.localScale.x, (float) ytarget, ybarR.localScale.z);
            }
        }
        
        if (cbar.localScale.y > 1){
            if(mbar.localScale.y < 1.6){
                ybarL.localScale = new Vector3(ybarL.localScale.x, (float) ytarget + mtarget, ybarL.localScale.z);
            }
            else{
                ybarL.localScale = new Vector3(ybarL.localScale.x, (float) ytarget, ybarL.localScale.z); 
            }
            
        }

        //if the cyan bar is less than 1.5 and the magenta bar 

        if (ytarget > 1){

        }
        

    }
            
    public float MapPercentToBar(int percent){
        return Mathf.Lerp (0, 3.2f, Mathf.InverseLerp (0, 100, percent));
    }


}