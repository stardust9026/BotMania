using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    public AudioClip[] soundEffects;
    public AudioSource soundSource;


    private void Awake()
    {
        if (Instance != null & Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    public void PlaySound(string soundName)
    {
        AudioClip clip = System.Array.Find(soundEffects, s => s.name == soundName);
        
        if (clip == null)
        {
            Debug.Log("Sound Not Found Warning: " + soundName);
            return;
        }
        soundSource.PlayOneShot(clip);
        Debug.Log("Play sound: " + soundName);
    }


}
