using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NodeBehavior : CircuitElem
{
    public string id;
    public String[] connectedToInit;
    public List<String> connectedTo;
    public bool connectedStart, connectedEnd;

    public override string GetID()
    {
        return id;
    }

    public override void Power(float power) {
        foreach (String s in connectedTo) {
            CircuitBehavior.Instance.levelElems[s].Power(power);
        }
    }

    public override bool UsesPower()
    {
        return false;
    }

    public int GetNumConnectedTo() {
        int num = 0;
        foreach (String s in connectedTo) {
            if (CircuitBehavior.Instance.levelElems[s].UsesPower()) {
                num++;
            }
        }
        return num;
    }
}
