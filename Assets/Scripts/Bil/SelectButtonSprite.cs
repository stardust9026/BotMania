using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectButtonSprite : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField]
    private Sprite unequippedSprite;

    [SerializeField]
    private Sprite equippedSprite;

    [SerializeField]
    private int buttonIndex;
    void Start()
    {
        if ((BilGameManager.Instance.GetCurrentRocket() + 1) == buttonIndex)
        {
            gameObject.GetComponent<Image>().sprite = equippedSprite;
        }
        else
        {
            gameObject.GetComponent<Image>().sprite = unequippedSprite;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
