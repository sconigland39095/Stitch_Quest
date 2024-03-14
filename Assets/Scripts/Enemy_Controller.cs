using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

// How Enemy Interacts w/ Wimpa
public enum EnemyType {
    NONE, 
    HURT,
    STEAL_THREAD
}

public class Enemy_Controller : MonoBehaviour
{
    public EnemyType enemyType;

    public bool playerInArea;
    private Rigidbody2D rb;
    private CapsuleCollider2D coll;

    private Renderer render;

    private Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<CapsuleCollider2D>();
        render = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Place attack animation here, figure out what enemy should do with group
            anim.SetBool("Attacking", true);
        }
        else{
            anim.SetBool("Attacking", false);
        }
    }
    
    // Setting enemy to attack
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
        }
        else if(other.CompareTag("Attack")){
            die();
        }
    }

    // Player left so enemy no longer attacks
    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            playerInArea = false;
        }
    }

    // Enemy [INTERACTS] w/ Player
    // was OnCollisionenter2D
    void OnCollisionStay2D(Collision2D collision){
        var player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            if (enemyType == EnemyType.HURT) {
                player.ChangeHealth(-1);
            }
            else if (enemyType == EnemyType.STEAL_THREAD) {
                if (!player.GetIfInvincible()) {
                    player.decrementMaterial();
                }
            }
        }
    }

    private void die(){ // Where player death is handled, will have animation and respawn later
        Debug.Log("Enemy death occurs");
        render.enabled = false;
        coll.enabled = false;
    }
}