using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnapObject : MonoBehaviour
{
    // Start is called before the first frame update
    public enum Shape
    {
        BigTriangle,
        SmallTriangle,
        TopTriangle,
        Square,
        LeftFin
    }

    public Shape shape;

    private bool isColliding = false;
    private bool hasCollided = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == shape.ToString() && hasCollided == false)
        {
            GameManager.Instance.KeepPlaying();
            if (collision.GetComponent<Rigidbody2D>())
            {
                //if (Mathf.DeltaAngle(collision.gameObject.GetComponent<Rigidbody2D>().rotation, this.gameObject.GetComponent<Rigidbody2D>().rotation) < 3f)
                ////if (collision.gameObject.transform.localRotation == this.transform.localRotation)
                //{
                //this.gameObject.GetComponent<PolygonCollider2D>().enabled = false;
                //collision.GetComponent<PolygonCollider2D>().enabled = false;
                collision.GetComponent<Rigidbody2D>().isKinematic = true;
                collision.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                //collision.isTrigger = true;
                //collision.GetComponent<Rigidbody2D>().simulated = false;
                collision.GetComponent<Rigidbody2D>().freezeRotation = true;
                collision.gameObject.transform.position = this.transform.position;
                SoundManager.Instance.PlaySound("Snapping");
                //GetComponent<Rigidbody2D>().MovePosition(this.gameObject.GetComponent<Rigidbody2D>().position);
                collision.gameObject.transform.localRotation = this.transform.localRotation;
                StartCoroutine(CheckCollisionAgain(collision));
                hasCollided = true;
                //collision.gameObject.transform.localRotation.eulerAngles.Set(collision.gameObject.transform.localRotation.x, collision.gameObject.transform.localRotation.y,this.transform.rotation.z);
                //GetComponent<Rigidbody2D>().SetRotation(this.gameObject.GetComponent<Rigidbody2D>().rotation);  
                //}
            }
        }
    }

    //private void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (collision.gameObject.tag == shape.ToString())
    //    {
    //        Debug.Log(collision.gameObject.tag + "Coming here");
    //        isColliding = true;
    //    }
    //}

    IEnumerator CheckCollisionAgain(Collider2D collision)
    {
        yield return new WaitForSeconds(2f);
        //collision.GetComponent<Rigidbody2D>().simulated = true;
        //yield return new WaitForSeconds(0.3f);
        if (!(this.gameObject.GetComponent<PolygonCollider2D>().IsTouching(collision)))
        {
            this.gameObject.GetComponent<PolygonCollider2D>().enabled = true;
            this.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 0;
            hasCollided = false;
        }
        else if(this.gameObject.GetComponent<PolygonCollider2D>().IsTouching(collision))
        {
            if (collision.gameObject.tag == shape.ToString())
            {
                Debug.Log(collision.gameObject.tag + "Coming here");
                this.gameObject.GetComponent<PolygonCollider2D>().enabled = false;
                collision.GetComponent<Rigidbody2D>().isKinematic = true;
                collision.GetComponent<PolygonCollider2D>().enabled = false;
                collision.GetComponent<Rigidbody2D>().simulated = false;
                BilGameManager.Instance.increaseCounter();
                collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder = -1;
                this.gameObject.GetComponent<SpriteRenderer>().sortingOrder = -1;
            }
        }
    }
}
