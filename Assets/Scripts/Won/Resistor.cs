using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resistor : CircuitNode
{
    public override NodeType Type 
    { 
        get => NodeType.Resistor;
    }

}
