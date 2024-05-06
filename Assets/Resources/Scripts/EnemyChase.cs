using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    //public EnemyType enemyType;
    // if steals thread, which thread steal
    //public YarnType yarnType;
    //EnemyPursue enemyPursue;
    //EnemyPatrol enemyPatrol;

    public bool playerInArea;
    private Rigidbody2D rb;
    //private CapsuleCollider2D coll;

    private Renderer render;
    private SpriteRenderer sprite;
    public Animator anim;
    //float killEnemyTime = 1f;

    public bool fleePointOnRight = true;
    public GameObject fleePoint;
    public float speed = 2f;

     AudioSource audioSource;

     [SerializeField] public AudioClip birdSFX1;
     [SerializeField] public AudioClip birdSFX2;

     [SerializeField] public AudioClip birdDefeat1;

     [SerializeField] public AudioClip birdDefeat2;

     [SerializeField] public AudioClip birdSlowWalk;

     [SerializeField] public AudioClip birdFastWalk;
    public bool startChasing = false;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        audioSource.clip = birdSlowWalk;
        audioSource.Play();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        /*
        if (enemyType == EnemyType.STEAL_THREAD) {
            rb.constraints = RigidbodyConstraints2D.FreezePositionY;
            rightYarn.sprite = null;
            leftYarn.sprite = null;
        }
        */
        
        sprite = GetComponent<SpriteRenderer>();
        //coll = GetComponent<CapsuleCollider2D>();
        render = GetComponent<Renderer>();

        //enemyPursue = GetComponent<EnemyPursue>();
        //enemyPatrol = GetComponent<EnemyPatrol>();
        if (this.gameObject.tag == "Boss Spawn") {
            startChasing = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(audioSource.isPlaying == false){ // Brute force fix for audio stopping
            audioSource.clip = birdSlowWalk;
            audioSource.Play();
        }
        /*
        // was: if (playerInArea)
        if(startChasing){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Place attack animation here, figure out what enemy should do with group
            anim.SetBool("Attacking", true);
            int attackNum= UnityEngine.Random.Range(1, 3);
            switch(attackNum){
                case 1:
                    audioSource.PlayOneShot(birdSFX1, .2f);
                    break;
                case 2:
                    audioSource.PlayOneShot(birdSFX2, .2f);
                    break;
                default:
                    Debug.Log("Invalid attack randomization.");
                    break;
            }
        }
        else{
            anim.SetBool("Attacking", false);
        }
        */
        audioSource.Stop();
        audioSource.clip = birdFastWalk;
        audioSource.Play();
            

        if (startChasing) {
            //Debug.Log("is moving");
            if (fleePointOnRight) {
                rb.MovePosition(rb.position + speed * Vector2.right * Time.deltaTime);
                //sprite.flipX = true;
            }
            else {
                rb.MovePosition(rb.position + speed * Vector2.left * Time.deltaTime);
                //sprite.flipX = true;
            }
        
        /*
        // if reached the flee point, stop moving
        if (Vector2.Distance(transform.position, fleePoint.transform.position) < 0.5f) {
            //Debug.Log("Freeze");
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        */
        } 
    }
    
    // Chase_Trigger code handles the below
    /*
    // Setting enemy to attack
    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log(other.name + " " + coll.name);
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
        }
    }

    // Player left so enemy no longer attacks
    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            playerInArea = false;
        }
    }
    */

    // Enemy [INTERACTS] w/ Player
    // was OnCollisionEnter2D
    void OnCollisionStay2D(Collision2D other){
        var player = other.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            player.ChangeHealth(-1);
        }
    }


    public void die(){ // Where player death is handled, will have animation and respawn later
        Debug.Log("dead");
        int deathNum = UnityEngine.Random.Range(1, 3);
            switch(deathNum){
                case 1:
                    audioSource.PlayOneShot(birdDefeat1, 1f);
                    break;
                case 2:
                    audioSource.PlayOneShot(birdDefeat2, 1f);
                    break;
                default:
                    Debug.Log("Invalid attack randomization.");
                    break;
            }
        //render.enabled = false;
        //coll.enabled = false;
        if (sprite.flipX) {
            anim.SetBool("Left", true);
        }
        else {
            anim.SetBool("Right", true);
        }

        audioSource.Stop();
        //Debug.Log(anim.GetBool("Right"));
        anim.SetBool("isDead", true);
        //Destroy(this.gameObject, killEnemyTime);
    }
}
