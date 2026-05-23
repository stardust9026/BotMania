using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedVFX : MonoBehaviour
{
    void Start()
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        var main = ps.main;

        if (Rocket.Instance.speed <= 300)
        {
            main.maxParticles = 0;
        } else if (Rocket.Instance.speed <= 1000)
        {
            main.maxParticles = 15;
        } else if (Rocket.Instance.speed <= 2000)
        {
            main.maxParticles = 25;
        } else
        {
            main.maxParticles = 50;
        }
    }


}
