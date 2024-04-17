using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncyPlatform : MonoBehaviour
{
    [SerializeField] float BounceFactor;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision){
        var player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            collision.gameObject.transform.SetParent(transform);
            player.changeJumpHeight(BounceFactor);
        }
    }
    private void OnCollisionExit2D(Collision2D collision){
        var player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            /*var prevGravity = Physics2D.gravity;
            Physics2D.gravity = new Vector2(0, -9.8f);*/
            collision.gameObject.transform.SetParent(null);
            player.changeJumpHeight(1/BounceFactor);
        }
    }
}
