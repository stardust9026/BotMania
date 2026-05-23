using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandCollision : MonoBehaviour
{
    Transform rightHandPos, leftHandPos;
    GameObject rightHandMarker, leftHandMarker;
    Rigidbody2D rbRight, rbLeft;

    void Start()
    {
        rightHandMarker = transform.GetChild(0).gameObject;
        leftHandMarker = transform.GetChild(1).gameObject;   
        rightHandPos = transform.Find("pointBody").Find("rightHand");
        leftHandPos = transform.Find("pointBody").Find("leftHand");
        rbRight = rightHandMarker.GetComponent<Rigidbody2D>();
        rbLeft = leftHandMarker.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float rightXLerp = Mathf.InverseLerp(0.4f, -0.5f, rightHandPos.transform.position.x);
        float leftXLerp = Mathf.InverseLerp(0.5f, -0.4f, leftHandPos.transform.position.x);
        float rightYLerp = Mathf.InverseLerp(-0.4f, 0.4f, rightHandPos.transform.position.y);
        float leftYLerp = Mathf.InverseLerp(-0.4f, 0.4f, leftHandPos.transform.position.y);

        Vector3 newRightPos =
            new Vector3(Mathf.Lerp(-1025f, 1025f, rightXLerp), Mathf.Lerp(-580f, 580f, rightYLerp), 0.0f);
        Vector3 newLeftPos =
            new Vector3(Mathf.Lerp(-1025f, 1025f, leftXLerp), Mathf.Lerp(-580f, 580f, leftYLerp), 0.0f);

        // if (Physics.Raycast (rightHandMarker.transform.position, direction, distance) == false) {
        //     transform.Translate(direction * distance);
        // }
        // else
        // {
        //     //you could either find out where it hit and go there, or just stay still, etc.
        // }

        rbRight.MovePosition(newRightPos);
        rbLeft.MovePosition(newLeftPos);
    }
}
