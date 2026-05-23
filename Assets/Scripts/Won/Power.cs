using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class Power : CircuitNode
{
    public bool isPositive;

    public override NodeType Type 
    { 
        get => isPositive ? NodeType.PowerPlus : NodeType.PowerNeg;
    }
}
