using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CircuitElem : MonoBehaviour
{

    // public abstract void SetPower(float power);
    public abstract string GetID();
    public abstract void Power(float power);
    public abstract bool UsesPower();
}
