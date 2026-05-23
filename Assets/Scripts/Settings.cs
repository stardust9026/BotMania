using System.Collections;
using System.Collections.Generic;
using com.rfilkov.kinect;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    KinectManager kinectManager;


    void Start()
    {
        kinectManager = GameObject.Find("/KinectController").GetComponent<KinectManager>();
    }

    void Update()
    {
        Debug.Log(HandTracker.yInputMult);
    }

    public void HandleCamXInput(float value)
    {
        HandTracker.xInputMult = value;
    }

    public void HandleCamYInput(float value)
    {
        HandTracker.yInputMult = value;
    }

    public void HandleMaxDepth(float value)
    {
        kinectManager.maxUserDistance = value;
    }

    public void HandleMinDepth(float value)
    {
        kinectManager.minUserDistance = value;
    }

    public void HandleMaxLRDepth(float value)
    {
        kinectManager.maxLeftRightDistance = value;
    }

    public void HandleResetTime(float value)
    {
        GameManager.Instance.timeOut = value;
    }
}
