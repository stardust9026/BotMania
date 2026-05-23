using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleStart : MonoBehaviour
{
    private bool leftPushed = false, rightPushed = false;


    public void PushButton(int num) // 0 for left, 1 for right
    {
        switch (num)
        {
            case 0:
                leftPushed = true;
                break;
            case 1:
                rightPushed = true;
                break;
        }
        if (leftPushed && rightPushed)
        {
            StartCoroutine("SwitchToStart");
        }
    }

    IEnumerator SwitchToStart()
    {
        yield return new WaitForSeconds(1f);
        MenuController.Instance.OnMenu();
    }
}
