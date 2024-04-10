using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
//using UnityEditor.Rendering;
using UnityEngine;
//using UnityEngine.InputSystem;
//using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    // Player's Objectives
    public int foundMole = 3;

    // Player Health
    public int maxHealth = 3;
    int curHealth;
    public int GetCurHealth() {
        return curHealth;
    }

    // Respawn Point
    public Transform respawnPt;

    // Player Invincibility
    public float timeInvincible = 0.5f;
    bool ifInvincible = false;
    float invincibleTimer;

    // Player Movement
    public float moveSpeed = 3f;
    Vector2 playerPos;
    Vector2 moveInput;
    SpriteRenderer sprite;
    Rigidbody2D rb;
    Animator animator;

    // Player Interacting w/ Items
    public float timeInteract = 0.1f;
    float interactTimer;
    bool interactPressed;
    public bool GetInteractPressed() {
        return interactPressed;
    }

    // Player's Weapon Swap (Hand -> Axe) Variables
    // checks if the axe was crafted
    public bool hasAxe = false;
    bool axeInHand = false;
    public bool GetAxeEquiped() {
        return axeInHand;
    }

    // Calling of Other Scripts
    // Player's Inventory
    //public Inventory inventory;
    //public CraftingScreen craftingScreen;
    public Timer timer;
    
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        curHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (ifInvincible) {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer < 0) {
                ifInvincible = false;
            }
        }
        
        if (interactPressed) {
            interactTimer -= Time.deltaTime;
            if (interactTimer < 0) {
                interactPressed = false;
            }
        }
    }

    // This function is called every fixed framerate frame, if the MonoBehaviour is enabled.
    void FixedUpdate()
    {
        /*
        if (!inventory.GetInventoryUp() || !craftingScreen.GetCraftingUp()) {
            if (moveInput != Vector2.zero) {
                //playerPos = rb.position;
                //playerPos = playerPos + moveSpeed * moveInput * Time.deltaTime;
                //rb.MovePosition(playerPos);  
            } 
        }
        */
        
        /*if (!inventory.GetInventoryUp() || !craftingScreen.GetCraftingUp()) {
            if (moveInput != Vector2.zero) {
                playerPos = rb.position;
                playerPos = playerPos + moveSpeed * moveInput * Time.deltaTime;
                rb.MovePosition(playerPos);
                animator.SetBool("isMoving", true);
                if (moveInput == Vector2.up) {
                    animator.SetBool("isMovingUp", true);
                    animator.SetBool("isMovingDown", false);
                    animator.SetBool("isMovingSide", false);
                }
                else if (moveInput == Vector2.down) {
                    animator.SetBool("isMovingDown", true);
                    animator.SetBool("isMovingUp", false);
                    animator.SetBool("isMovingSide", false);
                }
                else {
                    // if moving left
                    if (moveInput.x < 0) {
                        sprite.flipX = true;
                    }
                    // if moving right
                    else if (moveInput.x > 0) {
                        sprite.flipX = false;
                    }
                    animator.SetBool("isMovingSide", true);
                    animator.SetBool("isMovingDown", false);
                    animator.SetBool("isMovingUp", false);
                }
            }
            // idle
            else {
                animator.SetBool("isMoving", false);
                animator.SetBool("isMovingDown", false);
                animator.SetBool("isMovingUp", false);
                animator.SetBool("isMovingSide", false);
            }
        }*/
    }

    // Grab the directional input the player has given
    /*void OnMove(InputValue movementVal) 
    {
        moveInput = movementVal.Get<Vector2>();
        //Debug.Log("Moving...")
    }*/

    // Check if the player has hit the "Interact" button
    void OnInteract() 
    {
        //Debug.Log("Clicked button");
        interactPressed = true;
        interactTimer = timeInteract;
    }

    // Swap the Player's currently equiped weapon (hand or axe)
    void OnWeaponSwap() {
        if (hasAxe && !animator.GetBool("isMoving")) {
            if (axeInHand) {
                axeInHand = false;
                animator.SetBool("axeInHand", axeInHand);
                Debug.Log("Axe Unequiped");
            }
            else {
                axeInHand = true;
                animator.SetBool("axeInHand", axeInHand);
                Debug.Log("Axe Equiped");
            }  
        }
    }

    void OnInventory() {
        //inventory.ToggleInventory();
    }

    // Change Player's Health
    public void AlterHealth(int amount) 
    {
        // if take damage
        if (amount < 0) {
            if (ifInvincible) {
                return;
            }

            ifInvincible = true;
            invincibleTimer = timeInvincible;
        }

        // ensures health does not go above or below min/max
        curHealth = Mathf.Clamp(curHealth + amount, 0, maxHealth);
        Debug.Log(curHealth + "/" + maxHealth);

        // if dead
        if (curHealth == 0) {
            //rb.MovePosition(respawnPt.position);
            rb.transform.position = respawnPt.position;
            //timer.DetractTime();
            curHealth = maxHealth;
        }
    }
}
