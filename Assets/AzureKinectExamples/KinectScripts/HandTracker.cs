using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using com.rfilkov.kinect;

public class HandTracker : MonoBehaviour
{
    public ulong playerUserID;
    Transform lHand, rHand;
    Rigidbody2D rightRB, leftRB;
    private List<Vector2> leftBuffer = new List<Vector2>();
    private List<Vector2> rightBuffer = new List<Vector2>();
    private int bufferLength = 5;
    public static float xInputMult = 2.5f, yInputMult = 2;
    

    void Start()
    {
        lHand = transform.GetChild(0);
        rHand = transform.GetChild(1);

        rightRB = rHand.GetComponent<Rigidbody2D>();
        leftRB = lHand.GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        KinectManager kinectManager = KinectManager.Instance;

        Vector3 leftHandPos = kinectManager.GetJointPosition(playerUserID, (int)KinectInterop.JointType.HandLeft);
        Vector3 rightHandPos = kinectManager.GetJointPosition(playerUserID, (int)KinectInterop.JointType.HandRight);
        
        float rightXLerp = Mathf.InverseLerp(-0.2f * xInputMult, 0.25f * xInputMult,  rightHandPos.x);
        float leftXLerp = Mathf.InverseLerp(-0.25f * xInputMult, 0.2f * xInputMult, leftHandPos.x);
        float rightYLerp = Mathf.InverseLerp(0.35f * yInputMult, 0.75f * yInputMult, rightHandPos.y);
        float leftYLerp = Mathf.InverseLerp(0.35f * yInputMult, 0.75f * yInputMult, leftHandPos.y);

        Vector2 newRightPos = new Vector2(Mathf.Lerp(-1100, 1100, rightXLerp), Mathf.Lerp(-540, 540, rightYLerp));
        Vector2 newLeftPos = new Vector2(Mathf.Lerp(-1100, 1100, leftXLerp), Mathf.Lerp(-540, 540, leftYLerp));

        // lHand.position = newLeftPos;
        // rHand.position = newRightPos;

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
    }
}
