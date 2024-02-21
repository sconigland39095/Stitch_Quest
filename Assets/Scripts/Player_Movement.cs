using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player_Movement : MonoBehaviour
{

    /*public enum Direction
    {
        Left,
        Right,
        Still
    }*/
    [SerializeField] private Text materialCount;
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    [SerializeField] private int material_count; // Amount of material, can adjust starting amount in editor


    [SerializeField] private LayerMask jumpableGround;

    private Animator anim;

    [SerializeField]public GameObject SpawnPoint;

    private float dirX = 0f;
    
    // Defines move speed and jump force
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;

    //public Direction direction = Direction.Still;

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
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
        // Checks for directions and sets appropriate animation bools
        if(dirX > 0f){
            anim.SetBool("Move_Right", true);
        }
        else if(dirX < 0f){
            anim.SetBool("Move_Left", true);
        }
        else{
            anim.SetBool("Move_Left", false);
            anim.SetBool("Move_Right", false);
        }
    }

    private bool isGrounded(){ // Check if jumpable ground is below the player
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }

    public void incrementMaterial(){
        material_count++;
        materialCount.text = "Material: " + material_count;
    }
    public void decrementMaterial(){
        if(material_count > 0){
            material_count--;
            materialCount.text = "Material: " + material_count;
        }
    }
    public int checkMaterial(){
        return material_count;
    }

    public void die(){ // Where player death is handled, will have animation and respawn later
        Debug.Log("Death occurs");
        rb.bodyType = RigidbodyType2D.Static;
        Respawn();
    }

    private void Respawn(){
        rb.transform.position = SpawnPoint.transform.position;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}
