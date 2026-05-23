using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnPieces : MonoBehaviour
{
    // Start is called before the first frame update

    private Vector3 startPosition;
    private Vector2 screenBounds;
    void Start()
    {
        startPosition = this.transform.position;
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height,Camera.main.transform.position.z));
    }

    // Update is called once per frame
    void Update()
    {
        if(!((transform.position.x < screenBounds.x) && (transform.position.x > (screenBounds.x * -1))) || !((transform.position.y < screenBounds.y) && (transform.position.y > (screenBounds.y * -1))))
        { 
            BilGameManager.Instance.respawnPiece(startPosition, this.gameObject, this.gameObject.tag);
        }
    }
}
