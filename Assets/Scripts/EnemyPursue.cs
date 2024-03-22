using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
//using System.Diagnostics;

public class EnemyPursue : MonoBehaviour
{
    AIPath aiPath;
    private Rigidbody2D rb;
    SpriteRenderer sprite;
    [SerializeField] Transform startingPosition;
    [SerializeField] BoxCollider2D pursueRange;
    [SerializeField] Player_Movement player;
    bool inPursuit = false;
    public float pursuitCooldownTime = 1f;
    float pursuitCooldownTimer;

    // Start is called before the first frame update
    void Start()
    {
        aiPath = GetComponent<AIPath>();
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
            pursuitCooldownTimer = pursuitCooldownTime;
            //Debug.Log(startingPosition.position);
            //rb.transform.position = startingPosition.position;
            //Debug.Log("no touch");
        }

        if (!inPursuit) {
            pursuitCooldownTimer -= Time.deltaTime;
            if (pursuitCooldownTimer < 0) {
                rb.transform.position = startingPosition.position;
                //Debug.Log("despawn");
            }
        }

        // moving right
        if (aiPath.desiredVelocity.x >= 0.01f) {
            sprite.flipX = true;
        }
        // moving left
        else {
            sprite.flipX = false;
        }
    }
}
