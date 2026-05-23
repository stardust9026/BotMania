using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnFireworks : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField]
    private GameObject fireworksPrebab;
    void Start()
    {
        if(Rocket.Instance.efficiency > 0)
        {
            GameObject.Instantiate(fireworksPrebab, this.gameObject.transform);
        }   
    }
}
