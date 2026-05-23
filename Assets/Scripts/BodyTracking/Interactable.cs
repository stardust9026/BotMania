using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    /* "Interactable" classes are required to implement Select method, which is called after hand
     * hovers over it  for specified amount of time
    */
    public Hand handSelecting;
    public float selectTime;
    public abstract void Select();
    public virtual void Deselect() {}

    public virtual void Hover() { // hover over, but not selected yet
        handSelecting.SetAnimTime(selectTime);
    }
    public virtual void StopHover() {} // stop hovering, but not selected yet

    // void OnDisable()
    // {
    //     if (handSelecting != null) {
    //         handSelecting.OnTriggerExit2D(this.GetComponent<Collider2D>());
    //     }
    // }
}
