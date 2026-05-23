using System;
using System.Collections;
using System.Collections.Generic;
// using Microsoft.Azure.Kinect.BodyTracking;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchScene : Interactable
{
    public int sceneTo;
    static float animPlayTime = 6.0f, animStopTime = 0.1f;
    private bool isSelected = false, otherSelected = false;
    [SerializeField] Transform circle;

    [SerializeField] String botName;

    [SerializeField] Animator botAnimator;

    public override void Deselect()
    {
        // nothing to do
    }

    public override void Select()
    {
        if (Hand.enableBlock)
        {
            Hand.SetBlock(false);
        }
        GameManager.Instance.StartFadeOutSceneChange(sceneTo, 0.8f);
        //SceneManager.LoadScene(sceneTo);
    }

    public override void Hover()
    {
        base.Hover();
        if (Hand.enableBlock)
        {
            Hand.SetBlock(true);
        }
        StartManager.Instance.SelectBot(botName);
    }

    public override void StopHover()
    {
        if (Hand.enableBlock)
        {
            Hand.SetBlock(false);
        }
        StartManager.Instance.SelectBot("");
    }

    public void PlayAnim(bool grow)
    {
        if (grow)
        {
            isSelected = true;
            otherSelected = false;
            StartCoroutine(CircleAnim(animPlayTime, true, true));
            botAnimator.SetBool("isSelected", true);
        }
        else
        {
            isSelected = false;
            otherSelected = true;
            StartCoroutine(CircleAnim(animPlayTime, false, true));
            botAnimator.SetBool("isSelected", false);
        }
    }

    public void StopAnim()
    {
        if (isSelected)
        {
            isSelected = false;
            StartCoroutine(CircleAnim(animStopTime, true, false));
        }
        else if (otherSelected)
        {
            otherSelected = false;
            StartCoroutine(CircleAnim(animStopTime, false, false));
        }
        botAnimator.SetBool("isSelected", false);
    }

    public IEnumerator CircleAnim(float duration, bool grow, bool forward)
    {
        Vector3 startScale = circle.localScale;
        Vector3 endScale;
        float elapsed = 0f;

        if (grow) // grow
        {
            if (forward)
            {
                endScale = new Vector3(200, 200, 51);
            }
            else
            {
                endScale = new Vector3(100, 100, 50);
            }
        }
        else // shrink
        {
            if (forward)
            {
                endScale = new Vector3(60, 60, 50);
            }
            else
            {
                endScale = new Vector3(100, 100, 50);
            }
        }
    
        while (elapsed < duration)
        {
            if (forward && ((grow && !isSelected) || (!grow && !otherSelected)))
            {
                yield break;
            }
            elapsed += Time.deltaTime;
            circle.localScale = Vector3.Lerp(startScale, endScale, elapsed / duration);
            yield return null;
        }
    }
}
