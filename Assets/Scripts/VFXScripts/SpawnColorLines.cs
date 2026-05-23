using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnColorLines : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField]
    private GameObject colorLinesPrebab;
    void Start()
    {
        if(Rocket.Instance.efficiency > 0)
        {
            GameObject.Instantiate(colorLinesPrebab, this.gameObject.transform);
        }   
    }
}
