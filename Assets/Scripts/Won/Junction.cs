using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Junction : CircuitNode
{
    public override NodeType Type 
    { 
        get => NodeType.Conduct;
    }
}
