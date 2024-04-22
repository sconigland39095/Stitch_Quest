using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chase_Enemy : MonoBehaviour
{
    public bool playerInArea;
    private Rigidbody2D rb;
    //private CapsuleCollider2D coll;
    //private Renderer render;
    //private SpriteRenderer sprite;
    public Animator anim;
    float killEnemyTime = 1f;
    public float speed = 1f;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerInArea = true;
    }

    /*
    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Place attack animation here, figure out what enemy should do with group
            anim.SetBool("Attacking", true);
        }
        //else{
            //anim.SetBool("Attacking", false);
        //}


        if (fleePointOnRight) {
            rb.MovePosition(rb.position + speed * Vector2.right * Time.deltaTime);
            
            sprite.flipX = true;
            if (yarnType == YarnType.STANDARD) {
                leftYarn.sprite = Resources.Load<Sprite>("Sprites/Enemies/yarnballshadowpink");
            }
            else if (yarnType == YarnType.BOUNCY) {
                leftYarn.sprite = Resources.Load<Sprite>("Sprites/Enemies/yarnballshadowmint");
            }
            else if (yarnType == YarnType.STICKY) {
                leftYarn.sprite = Resources.Load<Sprite>("Sprites/Enemies/yarnballshadowyellow");
            }
            rightYarn.sprite = null;
        }
        
            
        // if reached the flee point, stop moving
        if (Vector2.Distance(transform.position, fleePoint.transform.position) < 0.5f) {
            //Debug.Log("Freeze");
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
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
    */
}
