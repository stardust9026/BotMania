using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulbBehavior : CircuitElem
{

    public string id;
    GameObject lightSprite;
    GameObject electricity;


    void Start()
    {
        lightSprite = transform.GetChild(0).gameObject;
        lightSprite.SetActive(false);
        electricity = transform.GetChild(1).gameObject;
        if (electricity != null)
            {
                electricity.SetActive(false);
            }
    }

    public override void Power(float power) {
        if (power  == 100 && electricity != null)
        {
            electricity.SetActive(true);
        }
        else if (power > 0) {
            lightSprite.SetActive(true);
            if (electricity != null)
            {
                electricity.SetActive(false);
            }
        } else {
            lightSprite.SetActive(false);
            if (electricity != null)
            {
                electricity.SetActive(false);
            }
        }
    }

    public override string GetID()
    {
        return id;
    }

    public override bool UsesPower()
    {
        return true;
    }

    
}
