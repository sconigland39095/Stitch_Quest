using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class boss_behavior : MonoBehaviour
{

    public enum action // Tracks current state of the boss
    {
        Idle,
        Moving,
        Waiting,
        Vulnerable,
        Resetting,
        FinalPhase
    }

    public action act;
    public bool fightStarted = false;

    public int health;

    //public float attackTimer;

    public GameObject enemyPrefab;

    public float attackWait;

    private BoxCollider2D coll;

    public Animator anim;

    [SerializeField] public float timeBetweenAttacks;

    [SerializeField] public Vector2 waitPosition;

    [SerializeField] public Vector2 vulnerablePosition;

    [SerializeField] public float speed;

    [SerializeField] public GameObject bossObject;
    // Start is called before the first frame update
    void Start()
    {
        act = action.Idle;
        health = 3;
        //attackTimer = 0;
        attackWait = 0;
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(act == action.FinalPhase){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            player.interactIndicator.SetActive(true);
            if(Input.GetButtonDown("Fire2") && player.isGrounded()){
                GameObject.DestroyImmediate(bossObject);
            }
        }
        //Debug.Log(act);
        float step = speed * Time.deltaTime;
        if(act == action.Resetting && fightStarted){
            act = action.Moving;
            Instantiate(enemyPrefab, transform.position, transform.rotation);
        }
        if(act == action.Moving){
            transform.position = Vector2.MoveTowards(transform.position, waitPosition, step);
            if(new Vector2(transform.position.x, transform.position.y) == waitPosition){
                act = action.Waiting;
                attackWait = timeBetweenAttacks;
            }
        }
        
        if(attackWait == 0 && act == action.Waiting){
            act = action.Vulnerable;
        }
        if(act == action.Vulnerable){
            transform.position = Vector2.MoveTowards(transform.position, vulnerablePosition, step);
        }
        if(fightStarted == true){
            //attackTimer--;
            if(attackWait > 0){
                attackWait--;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other){
        Debug.Log("OnTrigger activates");
        if (other.CompareTag("Player") && fightStarted == false)
        {
            fightStarted = true;
            act = action.Resetting;
        }
        else if(other.CompareTag("Attack") && other.IsTouching(coll) && act == action.Vulnerable){
            Debug.Log("Hit");
            health--;
            if(health == 0){
                act = action.FinalPhase;
            }
            else{
                act = action.Resetting;
            }
        }
    }
}
