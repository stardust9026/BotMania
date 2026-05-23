using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircuitBehavior : MonoBehaviour
{
    public static CircuitBehavior Instance {get; private set; }
    public GameObject lineCreatorPrefab;
    NodeSelect selectedFirst;
    public Dictionary<string, CircuitElem> levelElems = new Dictionary<string, CircuitElem>();
    float totalPower = 100.0f;
    public GameObject tempShortCircuitTxt;
    public List<String> connectedElems;
    public String[] connectedToInit;
    Dictionary<Tuple<NodeBehavior, NodeBehavior>, GameObject> lineRenderers = new Dictionary<Tuple<NodeBehavior, NodeBehavior>, GameObject>();

    private void Awake()
    {
        if (Instance != null & Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    void Start()
    {
        // init level element dictionary
        CircuitElem[] foundElems = FindObjectsOfType<CircuitElem>();
        for (int i = 0; i < foundElems.Length; i++) {
            levelElems.Add(foundElems[i].GetID(), foundElems[i]);
        }

        InitConnectedElems();
    }

    public void InitConnectedElems() {
        connectedElems.Clear();
        connectedElems.AddRange(connectedToInit); 
    }

    public void SelectNode(NodeSelect n) {
        if (selectedFirst == null) {
            selectedFirst = n;
        } else {
            NodeBehavior node1 = selectedFirst.GetComponent<NodeBehavior>();
            NodeBehavior node2 = n.GetComponent<NodeBehavior>();

            // draw line between selectedFirst and n
                GameObject lineRendObj = Instantiate(lineCreatorPrefab, transform);
                LineRenderer lineRend = lineRendObj.GetComponent<LineRenderer>();
                lineRend.SetPosition(0, new Vector3(selectedFirst.gameObject.transform.position.x, selectedFirst.gameObject.transform.position.y, -0.1f));
                lineRend.SetPosition(1, new Vector3(n.gameObject.transform.position.x, n.gameObject.transform.position.y, -0.1f));
                lineRenderers[Tuple.Create(node1, node2)] = lineRendObj;


                // update connection info
                Connect(node1);
                Connect(node2);

                // update power
                if (IsFullyConnected()) {
                    if (node1.GetNumConnectedTo() + node2.GetNumConnectedTo() == 0) {
                        ShortCircuit();
                    }
                    int numConnectedElems = GetNumConnectedTo();
                    node1.Power(totalPower / numConnectedElems);
                    node2.Power(totalPower / numConnectedElems);
                }

            // nodes already connected => need to disconnect
            // if (lineRenderers.ContainsKey(Tuple.Create(node1, node2)) || lineRenderers.ContainsKey(Tuple.Create(node2, node1))) {
            //     // delete line
            //     if (lineRenderers.ContainsKey(Tuple.Create(node1, node2))) {
            //         Destroy(lineRenderers[Tuple.Create(node1, node2)]);
            //         lineRenderers.Remove(Tuple.Create(node1, node2));
            //     } else {
            //         Destroy(lineRenderers[Tuple.Create(node2, node1)]);
            //         lineRenderers.Remove(Tuple.Create(node2, node1));
            //     }
            // } else { // nodes not already connected => need to connect

            //     // draw line between selectedFirst and n
            //     GameObject lineRendObj = Instantiate(lineCreatorPrefab, transform);
            //     LineRenderer lineRend = lineRendObj.GetComponent<LineRenderer>();
            //     lineRend.SetPosition(0, new Vector3(selectedFirst.gameObject.transform.position.x, selectedFirst.gameObject.transform.position.y, -0.1f));
            //     lineRend.SetPosition(1, new Vector3(n.gameObject.transform.position.x, n.gameObject.transform.position.y, -0.1f));
            //     lineRenderers[Tuple.Create(node1, node2)] = lineRendObj;


            //     // update connection info
            //     Connect(node1);
            //     Connect(node2);

            //     // update power
            //     if (IsFullyConnected()) {
            //         if (node1.GetNumConnectedTo() + node2.GetNumConnectedTo() == 0) {
            //             ShortCircuit();
            //         }
            //         int numConnectedElems = GetNumConnectedTo();
            //         node1.Power(totalPower / numConnectedElems);
            //         node2.Power(totalPower / numConnectedElems);
            //     }
            // }    

            StartCoroutine(n.handSelecting.ResetHand(n, 0.7f));
            StartCoroutine(selectedFirst.handSelecting.ResetHand(selectedFirst, 0.7f));
        }
    }

    public void DeselectNodes() {
        selectedFirst = null;
    }


    // connects a node and all of its connections to overall circuit
    void Connect(NodeBehavior n) {
        if (!connectedElems.Contains(n.id)) {
            connectedElems.Add(n.id);
        }
        foreach (String s in n.connectedTo) {
            if (!connectedElems.Contains(s)) {
                connectedElems.Add(s);
            }
        }
    }

    int GetNumConnectedTo() {
        int num = 0;
        foreach (String s in connectedElems) {
            if (CircuitBehavior.Instance.levelElems[s].UsesPower()) {
                num++;
            }
        }
        return num;
    }

    void ShortCircuit() {
        tempShortCircuitTxt.SetActive(true);
    }

    bool IsFullyConnected() {
        bool start = false, end = false;
        foreach (String s in connectedElems) {
            CircuitElem elem = CircuitBehavior.Instance.levelElems[s];
            if (elem.gameObject.GetComponent<NodeBehavior>() != null) {
                if (elem.GetComponent<NodeBehavior>().connectedStart) {
                    start = true;
                }
                if (elem.GetComponent<NodeBehavior>().connectedEnd) {
                    end = true;
                }
                if (start && end) {
                    return true;
                }
            }
        }
        return false;
    }
}
