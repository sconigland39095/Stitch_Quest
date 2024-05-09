using System.Collections;
using System.Collections.Generic;
using System.Security.Principal;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Android;

public class StickyPlatform : MonoBehaviour
{
    [SerializeField] float SlowdownFactor;
    [SerializeField] float JumpHeightFactor;

    public GameObject self;
    // Adjusts how much the sticky platform reduces speed and jump height respectively.

    public Vector2 new_down;

    //bool playerOn;

    public Player_Movement player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionEnter2D(Collision2D collision){
        player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            collision.gameObject.transform.SetParent(transform);
            player.changeMoveSpeed(SlowdownFactor);
            player.changeJumpHeight(JumpHeightFactor);
        }
    }
    private void OnCollisionStay2D(Collision2D collision){
        player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            /*var prevGravity = Physics2D.gravity;
            var newGravVector = self.transform.position - player.transform.position;
            Physics2D.gravity = newGravVector.normalized * 9.8f;
            //print(Physics2D.gravity);
            player.transform.Rotate(0, 0, Vector2.Angle(Physics2D.gravity, prevGravity));
            print("Angle rotated:" + Vector2.Angle(Physics2D.gravity, prevGravity));*/
            // Old code based around donut
            /*
            Debug.Log("donut pos:" + self.transform.position);
            Debug.Log("player pos:" + player.transform.position);
            var down_heading = self.transform.position - player.transform.position;
            var down_distance = down_heading.magnitude;
            var new_down = down_heading / down_distance;
            */
            //var new_down = self.transform.position;
            Vector2 closepoint = self.GetComponent<Collider2D>().ClosestPoint(player.transform.position);
            var down_heading = closepoint.x - player.transform.position.x;
            var isCeiling = false;
            //Debug.Log(down_heading);
            // 0.01 adds some leeway for the ceiling bit
            if(down_heading < -0.01){
                new_down = Vector2.left;
            }
            else if(down_heading > 0.01){
                new_down = Vector2.right;
            }
            else
            {
                Debug.Log("Gets in upsidedown bit");
                var relative_y_pos = closepoint.y - player.transform.position.y;
                if(relative_y_pos > 0)
                {
                    isCeiling = true;
                    new_down = Vector2.up;
                }
            }
            
            
            player.Stick(new_down, isCeiling);
            
        }
    }

    private void OnCollisionExit2D(Collision2D collision){
        player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            /*var prevGravity = Physics2D.gravity;
            Physics2D.gravity = new Vector2(0, -9.8f);*/
            
            player.Unstick();
            collision.gameObject.transform.SetParent(null);
            player.changeMoveSpeed(1/SlowdownFactor);
            player.changeJumpHeight(1/JumpHeightFactor);
        }
    }
}
