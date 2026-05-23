using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushObject : MonoBehaviour
{
    // Start is called before the first frame update
    void OnCollisionEnter2D(Collision2D collision)
    {
        //Debug.Log("enter collision");
        Rigidbody2D otherRb = collision.rigidbody;

        if (otherRb != null && !otherRb.isKinematic) // Ensure it's a dynamic Rigidbody2D
        {
            Vector2 impactDirection = collision.relativeVelocity.normalized;
            //float impactForce = collision.relativeVelocity.magnitude * otherRb.mass; // Adjust force magnitude

            otherRb.AddForce(impactDirection, ForceMode2D.Impulse);
        }
    }
}
