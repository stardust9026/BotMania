using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Load : CircuitNode
{
    SpriteRenderer lightSprite;
    Animator fanAnim;
    [SerializeField] LoadType loadType;
    GameObject electricitySprite;
    
    public enum LoadType
    {
        Bulb,
        Motor,
    }

    public override NodeType Type 
    { 
        get => NodeType.Load;
    }

    protected override void OnActivating()
    {
        if (loadType == LoadType.Bulb)
        {
            lightSprite = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        }
        else if (loadType == LoadType.Motor)
        {
            fanAnim = transform.GetChild(0).gameObject.GetComponent<Animator>();
        }
        electricitySprite = transform.GetChild(1).gameObject;
        Reset();
    }

    public override void Reset()
    {
        electricity = 0;
        if (loadType == LoadType.Bulb)
        {
            lightSprite.color = new Color(255, 255, 255, 0);
        }
        else if (loadType == LoadType.Motor)
        {
            fanAnim.SetBool("isSpinning", false);
        }
        if (electricitySprite != null)
        {
            electricitySprite.SetActive(false);
        }
    }

    public override void SendPower(float electricity)
    {
        this.electricity = electricity;
        if (loadType == LoadType.Bulb)
        {
            lightSprite.color = new Color(255, 255, 255, electricity / 100);
            SoundManager.Instance.PlaySound("BulbOn");
        }
        else if (loadType == LoadType.Motor)
        {
            fanAnim.SetBool("isSpinning", true);
            fanAnim.SetFloat("spinSpeed", electricity / 100);
        }

        if (electricity == 100 && electricitySprite != null)
        {
            electricitySprite.SetActive(true);
        }
        else if (electricity > 0 && electricitySprite != null)
        {
            electricitySprite.SetActive(false);
        }
    }

}
