using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    [SerializeField] private int material_count; // Amount of material, can adjust starting amount in editor


    [SerializeField] private LayerMask jumpableGround;

    private float dirX = 0f;
    // Defines move speed and jump force
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 14f;

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        // Checks for horizontal movement and applies it
        float dirX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(dirX*moveSpeed, rb.velocity.y);

        if (Input.GetButtonDown("Jump") && isGrounded()) // Jump
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    private bool isGrounded(){ // Check if jumpable ground is below the player
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }

    public void incrementMaterial(){
        material_count++;
    }
    public void decrementMaterial(){
        if(material_count > 0){
            material_count--;
        }
    }
    public int checkMaterial(){
        return material_count;
    }
}
