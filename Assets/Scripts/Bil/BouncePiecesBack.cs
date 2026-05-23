using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncePiecesBack : MonoBehaviour
{
    [SerializeField]
    private float speed;
    // Start is called before the first frame update
    void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D otherRb = collision.gameObject.GetComponent<Rigidbody2D>();

        if (otherRb != null && (!otherRb.isKinematic)) // Ensure it's a dynamic Rigidbody2D
        {
        Debug.Log("enter collision");
            //Vector2 impactDirection = collision.relativeVelocity.normalized;
            //float impactForce = collision.relativeVelocity.magnitude * otherRb.mass; // Adjust force magnitude
            //var collisionPoint = GetComponent<Collider>().ClosestPoint(transform.position);
            //var transform2D = new Vector2(transform.position.x, transform.position.y);
            //var collisionNormal = transform2D - collisionPoint;
            Vector2 direction = Vector2.Reflect(otherRb.velocity.normalized, collision.contacts[0].normal);
            Debug.Log("force is being applied");
            Debug.Log(direction);
            //otherRb.AddForce(direction * 10f, ForceMode2D.Force);
            otherRb.velocity = direction * speed;
        }
    }
}
