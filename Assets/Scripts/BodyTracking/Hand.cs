using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public class Hand : MonoBehaviour
{
    // static float hoverSelectTime;
    float currHoverTime;
    public bool isSelected = false;
    bool isHovered = false;
    bool triggered = false;
    static bool enableHold;
    static bool blockSelection = false;
    public static bool enableBlock = true;
    private Animator anim;
    public static bool blockAllHands = false;
    public static bool settingsBlock = false;

    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        anim.keepAnimatorStateOnDisable = true;
    }

    void Update()
    {
        Debug.Log(blockSelection);
    }

    void OnDisable()  // is this needed? idrk
    {
        if (blockSelection)
        {
            if (!isHovered)
            {
                blockSelection = false;
            }
        }
    }

    void OnEnable()
    {
        GetComponent<Animator>().SetBool("isPuck", GameManager.Instance.puckState);
        if (GameManager.Instance.puckState)
        {
            GetComponent<CircleCollider2D>().offset = new Vector2(0, 0);
        }
        else
        {
            GetComponent<CircleCollider2D>().offset = new Vector2(0.2f, -0.75f);
        }
    }

    public void SetAnimTime(float fillTime) {
        if (fillTime == 0) {
            anim.SetFloat("fillTime", 0.1f);
        } else {
            anim.SetFloat("fillTime", 7f / fillTime);
        }
        //anim.SetFloat("fillTime", 1f);
    }

    public static void EnableHold(bool enable) {
        enableHold = enable;
    }

    public static void EnableBlock(bool enable) {
        enableBlock = enable;
    }

    public static void SetBlock(bool block)
    {
        blockSelection = block;
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        // if (blockSelection || blockAllHands || settingsBlock)
        // {
        //     return;
        // }
        if (blockSelection)
        {
            return;
        }
        
        if (other.gameObject.CompareTag("Interactable") && ((!isSelected && !triggered) || enableHold)) {
            currHoverTime += Time.deltaTime;
            anim.SetBool("isFilling", true);
            other.GetComponent<Interactable>().handSelecting = this;
            other.GetComponent<Interactable>().Hover();
            isHovered = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // if (blockAllHands || settingsBlock)
        // {
        //     return;
        // }
        if (blockSelection)
        {
            if (!isHovered)
            {
                return;
            }
        }
        if (other.gameObject.CompareTag("Interactable") && ((!isSelected && !triggered) || enableHold)) {
            if (!anim.GetBool("isFilling"))
            {
                anim.SetBool("isFilling", true);
            }
            if (!isHovered)
            {
                // anim.SetBool("isFilling", true);
                isHovered = true;
                other.GetComponent<Interactable>().handSelecting = this;
                other.GetComponent<Interactable>().Hover();
            }

            if (other.GetComponent<Interactable>().handSelecting == null){
                other.GetComponent<Interactable>().handSelecting = this;
            } 
            
            currHoverTime += Time.deltaTime;
            if (currHoverTime >= other.GetComponent<Interactable>().selectTime) { // just get once earlier?
                isSelected = true;
                triggered = true;

                other.GetComponent<Interactable>().Select();

                if (other.gameObject.tag != "Interactable")
                {
                    OnTriggerExit2D(other);
                }
            }
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (blockSelection && !isHovered)
        {
            return;
        }

        triggered = false;
        isHovered = false;
        if (gameObject.activeSelf) {
            StartCoroutine(ResetHand(other.GetComponent<Interactable>(), 0f));
        }
    }


    public IEnumerator ResetHand(Interactable other, float waitTime) {
        yield return new WaitForSeconds(waitTime);
        anim.SetBool("isFilling", false);
        currHoverTime = 0f;
        if (other == null)
        {
            isSelected = false;
            yield break;
        }

        other.GetComponent<Interactable>().handSelecting = null;
        if (isSelected)
        {
            isSelected = false;
            other.Deselect();
        }
        else
        {
            other.GetComponent<Interactable>().StopHover();
        }
    }


}
