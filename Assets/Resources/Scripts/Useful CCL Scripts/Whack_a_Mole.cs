using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Whack_a_Mole : MonoBehaviour
{
    [SerializeField] GameObject drop;
    Animator animator;
   
    int foundMole = 1;
    bool isAlive = true;
    float killMoleTimer = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();  
    }

    /*
    // Update is called once per frame
    void Update()
    {
    }
    */

    // To hit the mole
    void OnCollisionStay2D(Collision2D other)
    {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        
        if (player != null) {
            if (player.GetInteractPressed() && player.GetAxeEquiped()) {
                // can only find each mole once
                if (foundMole > 0) {
                    foundMole -= 1;
                    player.foundMole -= 1;

                    Vector2 curObjPos = this.gameObject.transform.position;
                    animator.SetBool("isHit", true);
                    isAlive = false;
                    animator.SetBool("isAlive", isAlive);
                    Destroy(this.gameObject, killMoleTimer);

                    if (player.foundMole == 0) {
                        drop = Instantiate(drop);
                        drop.transform.position = curObjPos;
                    }
                }
            }
            else {
                animator.SetBool("isHit", false);
                animator.SetBool("isAlive", isAlive);
            }               
        }
    }

    // To make mole appear
    void OnTriggerEnter2D(Collider2D other) {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        
        if (player != null) {
            // if the mole is alive, do this
            if (isAlive) {
                animator.SetBool("onEnterSpace", true);
                animator.SetBool("isAlive", isAlive);
            }
        }
    }

    // To make mole disappear
    void OnTriggerExit2D(Collider2D other) {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        
        if (player != null) {
            // if the mole is alive, do this
            if (isAlive) {
                animator.SetBool("onEnterSpace", false);
                animator.SetBool("isAlive", isAlive);
            }
        }
    }
}