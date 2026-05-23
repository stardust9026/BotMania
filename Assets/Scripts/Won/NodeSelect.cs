using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NodeSelect : Interactable
{   
    SpriteRenderer spriteRend;
    private Color norm = new Color32(56, 0, 135, 255);
    private Color hover = new Color32(146, 69, 255, 255);

    void Start()
    {
        spriteRend = GetComponent<SpriteRenderer>();
        spriteRend.color = norm;
        selectTime = 1.7f;
    }

    public override void Select()
    {
        Circuit.Instance.SelectNode(this);
    }

    public override void Deselect()
    {
        spriteRend.color = norm;
        Circuit.Instance.DeselectNodes();
    }

    public override void Hover()
    {
        base.Hover();
        spriteRend.color = hover;
    }

    public override void StopHover()
    {
        base.StopHover();
        spriteRend.color = norm;
    }


}
