using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    Enemy_Controller enemyController;
    // For patroling (like a Goomba)
    public GameObject patrolPointLeft;
    public GameObject patrolPointRight;
    private Transform currentPatrolPoint;
    public float speed = 1f;
    //public bool playerInArea;
    private Rigidbody2D rb;
    //private CapsuleCollider2D coll;

    //private Renderer render;
    private SpriteRenderer sprite;
    //private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        enemyController = GetComponent<Enemy_Controller>();
        //anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        //coll = GetComponent<CapsuleCollider2D>();
        //render = GetComponent<Renderer>();
        currentPatrolPoint = patrolPointRight.transform;   
    }

    // Update is called once per frame
    void Update()
    {
        //Vector2 direction = currentPatrolPoint.position - transform.position;
        if(currentPatrolPoint == patrolPointRight.transform) {
            // go right
            sprite.flipX = true;
            //rb.velocity = new Vector2(speed, 0);
            rb.MovePosition(rb.position + speed * Vector2.right * Time.deltaTime);
        }
        else if (currentPatrolPoint == patrolPointLeft.transform) {
            // go left
            sprite.flipX = false;
            //rb.velocity = new Vector2(-speed, 0);
            rb.MovePosition(rb.position + speed * Vector2.left * Time.deltaTime);
        }

        if(Vector2.Distance(transform.position, currentPatrolPoint.position) < 0.5f && currentPatrolPoint == patrolPointRight.transform) {
            // if reached the right point, tell enemy to start heading left
            currentPatrolPoint = patrolPointLeft.transform;
        }
        else if(Vector2.Distance(transform.position, currentPatrolPoint.position) < 0.5f && currentPatrolPoint == patrolPointLeft.transform) {
            // if reached the left point, tell enemy to start heading right
            currentPatrolPoint = patrolPointRight.transform;
        }
    }
}
