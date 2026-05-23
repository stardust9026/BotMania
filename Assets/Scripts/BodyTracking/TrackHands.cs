using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TrackHands : MonoBehaviour
{
    Transform rightHandPos, leftHandPos;
    GameObject rightHandMarker, leftHandMarker;
    Rigidbody2D rightRB, leftRB;
    static float leftScrnBound, rightScrnBound, upScrnBound, downScrnBound;
    public static float smoothingDist;
    private List<Vector2> leftBuffer = new List<Vector2>();
    private List<Vector2> rightBuffer = new List<Vector2>();
    private int bufferLength = 10;

    void Start()
    {
        rightHandMarker = transform.GetChild(0).gameObject;
        leftHandMarker = transform.GetChild(1).gameObject;   
        rightHandPos = transform.Find("pointBody").Find("rightHand");
        leftHandPos = transform.Find("pointBody").Find("leftHand");

        rightRB = rightHandMarker.GetComponent<Rigidbody2D>();
        leftRB = leftHandMarker.GetComponent<Rigidbody2D>();
    }

    public static void SetBoundaries(float left, float right, float up, float down) {
        leftScrnBound = left;
        rightScrnBound = right;
        upScrnBound = up;
        downScrnBound = down;
    }

    void Update()
    {
        float rightXLerp = Mathf.InverseLerp(0.4f, -0.5f, rightHandPos.transform.position.x);
        float leftXLerp = Mathf.InverseLerp(0.5f, -0.4f, leftHandPos.transform.position.x);
        float rightYLerp = Mathf.InverseLerp(-0.4f, 0.4f, rightHandPos.transform.position.y);
        float leftYLerp = Mathf.InverseLerp(-0.4f, 0.4f, leftHandPos.transform.position.y);

        Vector2 newRightPos = new Vector2(Mathf.Lerp(leftScrnBound, rightScrnBound, rightXLerp), Mathf.Lerp(downScrnBound, upScrnBound, rightYLerp));
        Vector2 newLeftPos = new Vector2(Mathf.Lerp(leftScrnBound, rightScrnBound, leftXLerp), Mathf.Lerp(downScrnBound, upScrnBound, leftYLerp));
        leftBuffer.Add(newLeftPos);
        rightBuffer.Add(newRightPos);

        if (leftBuffer.Count > bufferLength)
        {
            leftBuffer.RemoveAt(0);
            rightBuffer.RemoveAt(0);
        }

        Vector2 leftTotal = new Vector2();
        Vector2 rightTotal = new Vector2();
        for (int i = 0; i < leftBuffer.Count; i++)
        {
            leftTotal += leftBuffer[i];
            rightTotal += rightBuffer[i];
        }

        leftRB.MovePosition(leftTotal / leftBuffer.Count);
        rightRB.MovePosition(rightTotal / rightBuffer.Count);

        // if (Vector2.Distance(rightRB.position, newRightPos) > smoothingDist) {
        //     rightRB.MovePosition(newRightPos);
        // }
        // if (Vector2.Distance(leftRB.position, newLeftPos) > smoothingDist) {
        //    leftRB.MovePosition(newLeftPos);
        // }

    }
}
