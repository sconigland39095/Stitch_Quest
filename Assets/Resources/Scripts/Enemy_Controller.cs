using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using Pathfinding;
using Unity.VisualScripting;
using UnityEditor;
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
    public YarnType yarnType;
    EnemyPursue enemyPursue;
    EnemyPatrol enemyPatrol;

    public bool playerInArea;
    private Rigidbody2D rb;
    private CapsuleCollider2D coll;

    private Renderer render;
    private SpriteRenderer sprite;
    public Animator anim;
    float killEnemyTime = 1f;

    public bool hasYarn = false;
    public SpriteRenderer rightYarn;
    public SpriteRenderer leftYarn;
    public bool fleePointOnRight = true;
    public GameObject fleePoint;
    public float speed = 1f;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        if (enemyType == EnemyType.STEAL_THREAD) {
            rb.constraints = RigidbodyConstraints2D.FreezePositionY;
            rightYarn.sprite = null;
            leftYarn.sprite = null;
        }
        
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

        if (enemyType == EnemyType.STEAL_THREAD && hasYarn) {
            //enemyPursue.aiPath.canMove = false;
            //enemyPursue.aiPath.maxSpeed = 0;
            enemyPursue.aiPath.enabled = false;
            enemyPursue.enabled = false;
            //rb.velocity = new Vector2(speed, 0);

            //playerPos = rb.position;
            //playerPos = playerPos + moveSpeed * moveInput * Time.deltaTime;
            //rb.MovePosition(playerPos);
            if (fleePointOnRight) {
                rb.MovePosition(rb.position + speed * Vector2.right * Time.deltaTime);
                
                sprite.flipX = true;
                if (yarnType == YarnType.STANDARD) {
                    leftYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowpink.png", typeof(Sprite));
                }
                else if (yarnType == YarnType.BOUNCY) {
                    leftYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowmint.png", typeof(Sprite));
                }
                else if (yarnType == YarnType.STICKY) {
                    leftYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowyellow.png", typeof(Sprite));
                }
                rightYarn.sprite = null;
            }
            else {
                rb.MovePosition(rb.position + speed * Vector2.left * Time.deltaTime);
                
                sprite.flipX = false;
                if (yarnType == YarnType.STANDARD) {
                    rightYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowpink.png", typeof(Sprite));
                }
                else if (yarnType == YarnType.BOUNCY) {
                    rightYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowmint.png", typeof(Sprite));
                }
                else if (yarnType == YarnType.STICKY) {
                    rightYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowyellow.png", typeof(Sprite));
                }
                leftYarn.sprite = null;
            }
            
            // if reached the flee point, stop moving
            if (Vector2.Distance(transform.position, fleePoint.transform.position) < 0.5f) {
                //Debug.Log("Freeze");
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }

            /*
            if(curPosOnFleePlath == patrolPointRight.transform) {
                // go right
                sprite.flipX = true;
                rb.velocity = new Vector2(speed, 0);
            }
            
            else if (currentPatrolPoint == patrolPointLeft.transform) {
                // go left
                sprite.flipX = false;
                rb.velocity = new Vector2(-speed, 0);
            }
            
            if(Vector2.Distance(transform.position, currentPatrolPoint.position) < 0.5f && currentPatrolPoint == patrolPointRight.transform) {
                // if reached the right point, tell enemy to start heading left
                currentPatrolPoint = patrolPointLeft.transform;
            }
            else if(Vector2.Distance(transform.position, currentPatrolPoint.position) < 0.5f && currentPatrolPoint == patrolPointLeft.transform) {
                // if reached the left point, tell enemy to start heading right
                currentPatrolPoint = patrolPointRight.transform;
            }
            */
        }
    }
    
    // Setting enemy to attack
    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log(other.name + " " + coll.name);
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
        }
        else if(other.CompareTag("Attack") && other.IsTouching(coll)){
            if (enemyType == EnemyType.STEAL_THREAD && hasYarn) {
                Player_Movement player = other.transform.parent.GetComponent<Player_Movement>();
                player.ChangeMaterialCount(+1, yarnType);
            }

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
                if (player.checkMaterial(yarnType) >= 1) {
                    hasYarn = true;
                    player.ChangeMaterialCount(-1, yarnType);
                }
            }
        }
    }

    private void die(){ // Where player death is handled, will have animation and respawn later
        Debug.Log("Enemy death occurs");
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