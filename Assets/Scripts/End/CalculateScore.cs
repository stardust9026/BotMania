using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CalculateScore : MonoBehaviour
{
    [SerializeField] private Transform wonBar, mageBar, bilBar;
    float maxSize = 5f;

    void Start()
    {
        int wonLvls = 0;
        for (int i = 0; i < Rocket.Instance.wonLvlsComplete.Length; i++)
        {
            if (Rocket.Instance.wonLvlsComplete[i])
            {
                wonLvls++;
            }
        }
        int bilLvls = (int)(Rocket.Instance.speed / 1000);

        int totalLvls = 0;
        if (wonLvls != 0)
        {
            UpdateBar(0, Rocket.Instance.power / 10.0f);
            totalLvls++;
        }
        if (bilLvls != 0)
        {
            UpdateBar(2, Rocket.Instance.speed / 3000f);
            totalLvls++;
        }
        if (Rocket.Instance.efficiency != 0)
        {
            UpdateBar(1, Rocket.Instance.efficiency / 3);
            totalLvls++;
        }

        Rocket.Instance.efficiency = Math.Min(Rocket.Instance.efficiency, 3);
        
        int creativity = (int)Math.Max((1 + 0.5f * (totalLvls - 1)) * (200 * (Math.Pow(2, bilLvls) + Math.Pow(2, Rocket.Instance.efficiency) - 2) + 150 * (Math.Pow(2, wonLvls) - 1) - 100) + 100, 100);
        
        GetComponent<TMP_Text>().text = "" + creativity;
    }

    void UpdateBar(int bot, float percentage) // 0 for won, 1, for mage, 2 for bil
    {
        switch (bot)
        {
            case 0:
                wonBar.localScale = new Vector3(wonBar.localScale.x, maxSize * Mathf.Lerp(0.4f, 1f, percentage), wonBar.localScale.z);
                break;
            case 1:
                mageBar.localScale = new Vector3(mageBar.localScale.x, maxSize * Mathf.Lerp(0.4f, 1f, percentage), mageBar.localScale.z);
                break;
            case 2:
                bilBar.localScale = new Vector3(bilBar.localScale.x, maxSize * Mathf.Lerp(0.4f, 1f, percentage), bilBar.localScale.z);
                break;
        }
    }


}
