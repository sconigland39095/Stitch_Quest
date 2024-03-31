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
    // if steals thread, which thread steal
    public YarnController.YarnType yarnType;
    EnemyPursue enemyPursue;
    EnemyPatrol enemyPatrol;

    public bool playerInArea;
    private Rigidbody2D rb;
    private CapsuleCollider2D coll;

    private Renderer render;
    private SpriteRenderer sprite;
    public Animator anim;
    float killEnemyTime = 1f;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        coll = GetComponent<CapsuleCollider2D>();
        render = GetComponent<Renderer>();

        enemyPursue = GetComponent<EnemyPursue>();
        enemyPatrol = GetComponent<EnemyPatrol>();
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
        else if(other.CompareTag("Attack") && other.IsTouching(coll)){ 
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
    // was OnCollisionEnter2D
    void OnCollisionStay2D(Collision2D other){
        var player = other.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            if (enemyType == EnemyType.HURT) {
                player.ChangeHealth(-1);
            }
            else if (enemyType == EnemyType.STEAL_THREAD) {
                player.ChangeMaterialCount(-1, yarnType);
            }
        }
    }

    private void die(){ // Where player death is handled, will have animation and respawn later
        //Debug.Log("Enemy death occurs");
        //render.enabled = false;
        //coll.enabled = false;
        if (sprite.flipX) {
            anim.SetBool("Right", true);
        }
        else {
            anim.SetBool("Left", true);
        }

        if (enemyPursue != null) {
            enemyPursue.aiPath.maxSpeed = 0;
        }
        else if (enemyPatrol != null) {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            sprite.flipX = false;
        }

        Debug.Log(anim.GetBool("Right"));
        anim.SetBool("isDead", true);
        Destroy(this.gameObject, killEnemyTime);
    }
}