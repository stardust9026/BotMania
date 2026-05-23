using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CircuitNode : MonoBehaviour
{
    public enum NodeType
    {
        PowerPlus,
        PowerNeg,
        Load,
        Resistor,
        Conduct,
        NonConduct
    }

    public string id;
    public float electricity;

    public String[] connectedToInit;

    public List<String> connectedTo;
    public abstract NodeType Type
    {
        get;
    }
    public void AddConnection(String nextNode) {
        connectedTo.Add(nextNode);
    }

    public void DeleteConnection(String nextNode) {
        connectedTo.Remove(nextNode);
    }

    public bool CheckConnection(String nextNode) {
        return connectedTo.Contains(nextNode);
    }

    void Awake()
    {
        // init connectedTo
        foreach (String s in connectedToInit) {
            connectedTo.Add(s);
        }
        OnActivating();
    }

    protected virtual void OnActivating() {}

    public virtual void SendPower(float electricity)
    {
        this.electricity = electricity;
    }

    public virtual void Reset() {}
}
