using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AltCtrl : MonoBehaviour
{
    private static AltCtrl Instance;
    private float secsAutoOff = 30.0f;
    private float timeEnabled = 0.0f;
    private bool childEnabled = false;
    private Transform lHand, rHand;
    private Vector3 lHandPosPrev, rHandPosPrev;

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        if (Instance != null & Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        lHand = transform.GetChild(0).GetChild(1);
        rHand = transform.GetChild(0).GetChild(0);
        lHandPosPrev = Vector3.zero;
        rHandPosPrev = Vector3.zero;
    }

    public void OnChildEnable(bool on)
    {
        timeEnabled = 0.0f;
        childEnabled = on;

        transform.GetChild(0).gameObject.SetActive(on);
        lHand.localPosition = Vector3.zero;
        rHand.localPosition = Vector3.zero;
    }

    void Update()
    {
        if (childEnabled)
        {   if (lHand.localPosition == lHandPosPrev && rHand.localPosition == rHandPosPrev)
            {
                timeEnabled += Time.deltaTime;
                if (timeEnabled >= secsAutoOff)
                {
                    OnChildEnable(false);
                }
            }
            else
            {
                timeEnabled = 0.0f;
            }

            lHandPosPrev = lHand.localPosition;
            rHandPosPrev = rHand.localPosition;
        }
    }

}
