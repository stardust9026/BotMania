using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

[RequireComponent(typeof(VisualEffect))]
class PlayFireWorkAudio : VFXOutputEventAbstractHandler
{
    public override bool canExecuteInEditor => true; 
    [SerializeField]
    private GameObject audioSource;
    
    [SerializeField]
    private AudioClip fireworkSound;   
    public override void OnVFXOutputEvent(VFXEventAttribute eventAttribute)
    {
        //if (audioSource != null)
        //{
        //    audioSource.Play();
        //}
        GameObject.Instantiate(audioSource);
        audioSource.GetComponent<AudioSource>().clip = fireworkSound;
        audioSource.GetComponent<AudioSource>().Play();
    }
}

