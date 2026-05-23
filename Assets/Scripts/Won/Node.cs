using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : CircuitNode
{

    public override NodeType Type 
    { 
        get => NodeType.Conduct;
    }
}
