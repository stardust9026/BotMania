using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoteCTRL : MonoBehaviour
{
    Transform lHand, rHand;
    private float lSpeed = 20f;
    void Start()
    {
        lHand = transform.GetChild(0);
        rHand = transform.GetChild(1);
    }

    void Update()
    {
        lHand.position += new Vector3(Input.GetAxis("Horizontal") * lSpeed, Input.GetAxis("Vertical") * lSpeed, 0);
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        rHand.position = new Vector3(mousePos.x, mousePos.y, 0);
    }
}
