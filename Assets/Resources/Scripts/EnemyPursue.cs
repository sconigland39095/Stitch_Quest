using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using UnityEditor;
//using System.Diagnostics;

public class EnemyPursue : MonoBehaviour
{
    public AIPath aiPath;
    Enemy_Controller enemyController;

    private Rigidbody2D rb;
    SpriteRenderer sprite;
    [SerializeField] Transform startingPosition;
    [SerializeField] BoxCollider2D pursueRange;
    [SerializeField] Player_Movement player;
    bool inPursuit = false;
    bool wasPursueing = false;
    public float pursuitCooldownTime = 1f;
    float pursuitCooldownTimer;

    // Start is called before the first frame update
    void Start()
    {
        aiPath = GetComponent<AIPath>();
        enemyController = GetComponent<Enemy_Controller>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        //Debug.Log(startingPosition.position);
        aiPath.canMove = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (player.coll.IsTouching(pursueRange)) {
            //Debug.Log("touching");
            aiPath.canMove = true;
            inPursuit = true;
        }
        else if (!player.coll.IsTouching(pursueRange) && inPursuit == true) {
            aiPath.canMove = false;
            inPursuit = false;
            wasPursueing = true;
            pursuitCooldownTimer = pursuitCooldownTime;
            //Debug.Log(startingPosition.position);
            //rb.transform.position = startingPosition.position;
            //Debug.Log("no touch");
        }

        if (!inPursuit && wasPursueing) {
            pursuitCooldownTimer -= Time.deltaTime;
            if (pursuitCooldownTimer < 0) {
                enemyController.anim.SetBool("isDead", true);
                if (sprite.flipX) {
                    enemyController.anim.SetBool("Right", true);
                }
                else {
                    enemyController.anim.SetBool("Left", true);
                }
                Invoke("Respawn", pursuitCooldownTime +0.5f);
            }
        }

        // moving right
        if (aiPath.desiredVelocity.x >= 0.01f) {
            sprite.flipX = true;
        }
        // moving left
        else {
            sprite.flipX = false;
            if (enemyController.hasYarn) {
                if (enemyController.yarnType == YarnType.STANDARD) {
                    enemyController.rightYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowpink.png", typeof(Sprite));
                }
                else if (enemyController.yarnType == YarnType.BOUNCY) {
                    enemyController.rightYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowmint.png", typeof(Sprite));
                }
                else if (enemyController.yarnType == YarnType.STICKY) {
                    enemyController.rightYarn.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Enemies/yarnballshadowyellow.png", typeof(Sprite));
                }
                enemyController.leftYarn.sprite = null;
            }
        }
    }

    void Respawn() {
        enemyController.anim.SetBool("isDead", false);
        enemyController.anim.SetBool("Right", false);
        enemyController.anim.SetBool("Left", false);

        rb.transform.position = startingPosition.position;
        aiPath.canMove = false;
        inPursuit = false;
        wasPursueing = false;
        pursuitCooldownTimer = 0f;
    }
}
