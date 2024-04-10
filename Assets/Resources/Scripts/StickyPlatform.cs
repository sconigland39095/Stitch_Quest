using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickyPlatform : MonoBehaviour
{
    [SerializeField] float SlowdownFactor;
    [SerializeField] float JumpHeightFactor;
    // Adjusts how much the sticky platform reduces speed and jump height respectively.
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
            player.changeMoveSpeed(SlowdownFactor);
            player.changeJumpHeight(JumpHeightFactor);
        }
    }

    private void OnCollisionExit2D(Collision2D collision){
        var player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            collision.gameObject.transform.SetParent(null);
            player.changeMoveSpeed(1/SlowdownFactor);
            player.changeJumpHeight(1/JumpHeightFactor);
        }
    }
}
