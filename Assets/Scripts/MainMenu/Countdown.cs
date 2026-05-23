using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Countdown : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    private SpriteRenderer spriteRend;
    public bool wasTriggered = false;

    void Start()
    {
        spriteRend = GetComponent<SpriteRenderer>();
    }
    public IEnumerator TriggerCount()
    {
        yield return new WaitForSeconds(1f);

        spriteRend.sprite = sprites[3];
        yield return new WaitForSeconds(1f);

        spriteRend.sprite = sprites[2];
        yield return new WaitForSeconds(1f);

        spriteRend.sprite = sprites[1];
        yield return new WaitForSeconds(1f);

        spriteRend.sprite = sprites[0];
    }

    public void StartCount()
    {
        StartCoroutine("TriggerCount");
    }

    public void StopCount()
    {
        StopCoroutine("TriggerCount");
        spriteRend.sprite = null;
    }
}
