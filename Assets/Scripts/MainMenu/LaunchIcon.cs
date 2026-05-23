using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchIcon : MonoBehaviour
{
    void Start()
    {
        GetComponent<Animator>().SetBool("isPulsing", GameManager.Instance.comingFromGame);
    }
}
