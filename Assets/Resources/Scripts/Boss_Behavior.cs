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
    public bool endPhase1 = false;
    public bool endPhase2 = false;
    public bool bossDead = false;
    public bool fightStarted = false;

    public int health;

    //public float attackTimer;

    public GameObject enemyPrefab;

    public float attackWait;

    private BoxCollider2D coll;

    public Animator anim;

    [SerializeField] public float timeBetweenAttacks;

    //[SerializeField] public Vector2 startPosition;

    [SerializeField] public Vector2 vulnerablePosition1;
    [SerializeField] public Vector2 vulnerablePosition2;
    [SerializeField] public Vector2 vulnerablePosition3;

    //public Vector2 currVulnPos;

    [SerializeField] public float speed;

    [SerializeField] public Vector3 enemySpawnOffset1;
    [SerializeField] public Vector3 enemySpawnOffset2;
    [SerializeField] public Vector3 enemySpawnOffset3;
    [SerializeField] public Vector3 enemySpawnOffset4;
    [SerializeField] public Vector3 enemySpawnOffset5;
    [SerializeField] public Vector3 enemySpawnOffset6;

    [SerializeField] public AudioClip laugh;

    [SerializeField] public AudioClip death;

    AudioSource audioSource;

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
        audioSource = GetComponent<AudioSource>();
        //currVulnPos = vulnerablePosition1;
    }

    // Update is called once per frame
    void Update()
    {
        if(act == action.FinalPhase){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            player.interactIndicator.SetActive(true);
            if(Input.GetButtonDown("Fire2") && player.isGrounded()){
                anim.SetBool("TiedUp", true);
                audioSource.PlayOneShot(death, 1f);
                //GameObject.DestroyImmediate(bossObject);
                bossDead = true;
            }
        }
        //Debug.Log(act);
        float step = speed * Time.deltaTime;
        if(act == action.Resetting && fightStarted){
            act = action.Moving;
            anim.SetBool("Attack", true);
            //Instantiate(enemyPrefab, transform.position + enemySpawnOffset1, transform.rotation);
        }
        /*if(act == action.Moving){
            
            
        }*/
        if(attackWait <= 0)
        {
            anim.SetBool("Attack", true);
            switch (health)
            {
                case 3:
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset1, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset2, transform.rotation);
                    break;
                case 2:
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset1, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset2, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset3, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset4, transform.rotation);
                    break;
                case 1:
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset1, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset2, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset3, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset4, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset5, transform.rotation);
                    Instantiate(enemyPrefab, transform.position + enemySpawnOffset6, transform.rotation);
                    break;
            }
            attackWait = timeBetweenAttacks;
        }
        if(/*attackWait <= 0 && */act == action.Waiting){
            act = action.Vulnerable;
        }
        if(act == action.Vulnerable){
            //transform.position = Vector2.MoveTowards(transform.position, vulnerablePosition, step);
            switch (health)
            {
                case 3:
                    transform.position = vulnerablePosition1;
                    break;
                case 2:
                    transform.position = vulnerablePosition2;
                    break;
                case 1:
                    transform.position = vulnerablePosition3;
                    break;
            }
        }
        if(fightStarted == true){
            //attackTimer--;
            if(attackWait > 0){
                attackWait -= Time.deltaTime;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other){
        //Debug.Log("OnTrigger activates");
        if (other.CompareTag("Player") && fightStarted == false)
        {
            audioSource.PlayOneShot(laugh, 1f);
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
                if (health == 2) {
                    endPhase1 = true;
                }
                else if (health == 1) {
                    endPhase2 = true;
                }
            }
        }
    }

    void move(){
        //transform.position = waitPosition;
        //transform.position = Vector2.MoveTowards(transform.position, waitPosition, step);
        //if(new Vector2(transform.position.x, transform.position.y) == waitPosition){
        act = action.Waiting;
        anim.SetBool("Attack", false);
        anim.SetBool("Waiting", true);
        attackWait = timeBetweenAttacks;
        //}
    }
}
