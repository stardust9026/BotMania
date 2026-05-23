using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsReset : MonoBehaviour
{
    // sliders
    public Slider camXInput, camYInput, maxDepth, minDepth, maxLRDepth, resetTime;

    private float defCamXInput, defCamYInput, defMaxDepth, defMinDepth, defMaxLRDepth, defResetTime;

    void Start()
    {
        // intialize default values
        defCamXInput = camXInput.value;
        defCamYInput = camYInput.value;
        defMaxDepth = maxDepth.value;
        defMinDepth = minDepth.value;
        defMaxLRDepth = maxLRDepth.value;
        defResetTime = resetTime.value;
    }

    public void ResetToDefault()
    {
        camXInput.value = defCamXInput;
        camYInput.value = defCamYInput;
        maxDepth.value = defMaxDepth;
        minDepth.value = defMinDepth;
        maxLRDepth.value = defMaxLRDepth;
        resetTime.value = defResetTime;
    }
}
