using System;
using System.Collections;
using System.Collections.Generic;
//using System.Numerics;

//using System.Diagnostics;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class Player_Movement : MonoBehaviour
{
    public enum action // Currently uses idle for anything that isn't collect or attack, will change if need to detect moving or jumping
    {
        idle,
        move,
        jump,
        collect,
        attack
    }
    public action Act;
    public enum Direction
    {
        Left,
        Right
    }

    // Player Inventory for Key Items
    //public List<string> keyItemInventory = new List<string>();
    public Inventory playerInventory;

    //public bool isCollecting;
    [SerializeField] private TextMeshProUGUI materialCount;
    [SerializeField] private TextMeshProUGUI standardMaterialCount;
    [SerializeField] private TextMeshProUGUI bouncyMaterialCount;
    [SerializeField] private TextMeshProUGUI stickyMaterialCount;

    [SerializeField] int material_count; // Amount of material, can adjust starting amount in editor
    int standard_material_count;
    int bouncy_material_count;
    int sticky_material_count;

    public Platform_Craft platformCraft;
    public bool doorJustUnlocked = false;

    // private -> public so npc can access
    public Rigidbody2D rb;
    public BoxCollider2D coll;

    [SerializeField] private LayerMask jumpableGround;

    // private -> public so npc can access
    public Animator anim;

    GameObject SpawnPoint;
    public void SetSpawnPoint(GameObject checkpoint) {
        SpawnPoint = checkpoint;
    }

    [SerializeField] public GameObject Attack_Right_Hitbox;

    [SerializeField] public GameObject Attack_Left_Hitbox;

   // private float dirX = 0f;
    
    // Defines move speed and jump force
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;

    [SerializeField] private Vector2 defaultGravityForce;

    private Vector2 gravityForce;

    // Audio Source

    AudioSource audioSource;

    // private -> public so npc can access

    // Sound effects
    //[SerializeField] public AudioSource stitchSoundEffect;

    [SerializeField] public AudioClip attackSFX1;

    [SerializeField] public AudioClip attackSFX2;

    [SerializeField] public AudioClip attackSFX3;
    [SerializeField] public AudioClip terrainWalk;

    [SerializeField] public AudioClip platformPlace;

    [SerializeField] public AudioClip collectSFX;

    [SerializeField] public AudioClip knitSFX;

    [SerializeField] public AudioClip errorSFX;

    [SerializeField] private int stitchLength;
    [SerializeField] private int attackLength;

    // has "currentPlatformToPlace" been set to something
    bool platformToPlaceSet = false;
    // The Platform player is trying to place (yarn + platform type)
    GameObject currentPlatformToPlace = null;
    Rigidbody2D rbPlat;
    [SerializeField] float platformTransparency = 0.5f;
    [SerializeField] float platformSpeed = 5f;

    [SerializeField] public GameObject platformPrefab; // Platform

    [SerializeField] public GameObject stickyPlatformPrefab; // Platform

    [SerializeField] public GameObject bouncyPlatformPrefab; // Platform

    [SerializeField] public GameObject donutPlatformPrefab;

    [SerializeField] public GameObject stickyDonutPlatformPrefab;

    [SerializeField] public GameObject bouncyDonutPlatformPrefab;

    [SerializeField] public GameObject trianglePlatformPrefab;

    [SerializeField] public GameObject stickyTrianglePlatformPrefab;

    [SerializeField] public GameObject bouncyTrianglePlatformPrefab;

    [SerializeField] public GameObject interactIndicator;
    [SerializeField] public GameObject talkIndicator;
    [SerializeField] public GameObject grappleIndicator;
    public GameObject playerDialogueBox;

    [SerializeField] public float coyoteTime;

    public float jumpTime = 0;

    public float currCoyoteTime = 0; // Time that indicates still being able to jump when falling off a platform

    bool coyoteTimeActivator; // Indicates if was grounded on previous frame

    // Time delay before player can collect material again
    public float collectTime = 0.5f;
    // made public so NPC can access
    public bool ifCollecting = false;
    // made public so NPC can access
    public float collectTimer;

    // Time delay before player can attack again
    public float attackTime = 0.5f;
    public bool ifAttacking = false;
    public float attackTimer;
    public bool canMove = true;

    // Player Health
    [SerializeField] int maxHealth = 3;
    int curHealth;
    public int GetCurHealth() {
        return curHealth;
    }
    [SerializeField] List<Image> hearts = new List<Image>();
    Sprite fullHeart;
    Sprite damageHeart;
    // Player Invincibility (for enemy taking health from player)
    public float playerTimeInvincible = 0.5f;
    bool playerIfInvincible = false;
    float playerInvincibleTimer;

    // Material Invincibility (for enemy taking material from player)
    public float materialTimeInvincible = 0.5f;
    bool materialIfInvincible = false;
    float materialInvincibleTimer;
    // Hold Button Timer
    float holdKeyTimer;
    float holdKeyDur = 0.25f;

    public Direction direction;

    public Vector3 animScale;

    public bool isStick;
    public bool isStickCeiling;

    public float currOneShotTime = 0;
    // Start is called before the first frame update
    private void Start()
    {
        playerInventory = GetComponent<Inventory>();
        platformCraft = GetComponent<Platform_Craft>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        Attack_Right_Hitbox.SetActive(false);
        Attack_Left_Hitbox.SetActive(false);
        direction = Direction.Right;
        Act = action.idle;
        isStick = false;
        
        interactIndicator.SetActive(false);
        talkIndicator.SetActive(false);
        grappleIndicator.SetActive(false);
        if (playerDialogueBox != null) {
            playerDialogueBox.SetActive(false);

        }
        
        /*
        materialCount.text = "" + material_count;
        standardMaterialCount.text = "" + standard_material_count;
        bouncyMaterialCount.text = "" + bouncy_material_count;
        stickyMaterialCount.text = "" + sticky_material_count;
        */
        materialCount.text = returnNumberText(material_count);
        standardMaterialCount.text = returnNumberText(standard_material_count);
        bouncyMaterialCount.text = returnNumberText(bouncy_material_count);
        stickyMaterialCount.text = returnNumberText(sticky_material_count);

        curHealth = maxHealth;
        fullHeart = Resources.Load<Sprite>("Sprites/UI/HealthUIFull");
        damageHeart = Resources.Load<Sprite>("Sprites/UI/HealthUIEmpty");

        Physics2D.queriesHitTriggers = false; // Set to false to avoid the ground check hitting triggers
        gravityForce = defaultGravityForce;
    }


    private void FixedUpdate(){  // Place physics related calculations in FixedUpdate
        rb.AddForce(gravityForce); // Used instead of usual gravity for the purposes of sticking
    }
    // Update is called once per frame
    private void Update()
    {
        // Text Box Follows Player
        if (playerDialogueBox != null) {
            playerDialogueBox.transform.position = new UnityEngine.Vector2(transform.position.x + 0, transform.position.y + 0);
        }
        //Debug.Log(isGrounded());
        //Debug.Log(Act);
        //Debug.Log(currCoyoteTime);
        action prevAct = Act;
        //Debug.DrawLine(transform.position, transform.up + transform.position, Color.blue, 0.1f);
        //Debug.DrawLine(transform.position, transform.right + transform.position, Color.red, 0.1f);
        if (isGrounded()) {
            anim.SetBool("Grounded", true);
        }
        else {
            anim.SetBool("Grounded", false);
        }
        //Debug.Log(collectTime);
        //Debug.Log(jumpTime);
        //Debug.Log(isCollecting);
        //Debug.Log(isGrounded());
        if(jumpTime > 0){
            jumpTime -= Time.deltaTime;
        }

        if(currCoyoteTime > 0){
            currCoyoteTime -= Time.deltaTime;
        }

        if(currOneShotTime > 0){
            currOneShotTime -= Time.deltaTime;
        }

        if (ifCollecting) {
            collectTimer -= Time.deltaTime;
            if (collectTimer < 0) {
                anim.SetBool("Stitch_Normal", false);
                anim.SetBool("Stitch_Sticky", false);
                anim.SetBool("Stitch_Bouncy", false);
                //anim.SetBool("Collecting", false);
                rb.bodyType = RigidbodyType2D.Dynamic;
                Act = action.idle;
                collectTimer = 0f;
                ifCollecting = false;
            }
        }

        if (ifAttacking) {
            attackTimer -= Time.deltaTime;
            if (attackTimer < 0) {
                //Debug.Log("Ends attack");
                attackTimer = 0f;
                ifAttacking = false;
                canMove = true;
                anim.SetBool("Attack", false);
                Act = action.idle;
                Attack_Right_Hitbox.SetActive(false);
                Attack_Left_Hitbox.SetActive(false);
            }
        }

        /*if (collectTimer == 0 && Act == action.collect) {
            anim.SetBool("Stitch_Normal", false);
            anim.SetBool("Stitch_Sticky", false);
            anim.SetBool("Stitch_Bouncy", false);
            //anim.SetBool("Collecting", false);
            rb.bodyType = RigidbodyType2D.Dynamic;
            Act = action.idle;
        }*/
        /*if (ifAttacking == false && Act == action.attack) {
            Debug.Log("Ends attack 2");
            anim.SetBool("Attack", false);
            Act = action.idle;
            Attack_Right_Hitbox.SetActive(false);
            Attack_Left_Hitbox.SetActive(false);
        }*/

        if (playerIfInvincible) {
            playerInvincibleTimer -= Time.deltaTime;
            if (playerInvincibleTimer < 0) {
                playerIfInvincible = false;
            }
        }

        if (materialIfInvincible) {
            materialInvincibleTimer -= Time.deltaTime;
            if (materialInvincibleTimer < 0) {
                materialIfInvincible = false;
            }
        }

        if (doorJustUnlocked) {
            interactIndicator.SetActive(false);
            doorJustUnlocked = false;
        }

        // If Player is allowed to move, that means they can do actions
        if (canMove) {
            // Checks for horizontal movement and applies it
            // as long as player isn't attacking (or collecting)
            if (ifAttacking) {
                Act = action.attack;
                float dirX = 0;
                rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);
                anim.SetBool("Move", false);
                //Debug.Log("Attack bool 1");
                anim.SetBool("Attack", true);
            }
            else if (ifCollecting) {
                float dirX = 0;
                rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);
                anim.SetBool("Move", false);
                //anim.SetBool("Collecting", true);
            }
            // was just an Else
            else {
                float dirX = Input.GetAxisRaw("Horizontal");
                rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);

                // Checks for directions and sets appropriate animation bools
                if (dirX > 0f) {
                    anim.SetBool("Move", true);
                    if (direction == Direction.Left) { // Direction is changing
                        Flip();
                    }
                    direction = Direction.Right;
                    Act = action.move;
                }
                else if (dirX < 0f) {
                    anim.SetBool("Move", true);
                    if (direction == Direction.Right) { // Direction is changing
                        Flip();
                    }
                    direction = Direction.Left;
                    Act = action.move;
                }
                else {
                    anim.SetBool("Move", false);
                    Act = action.idle;
                }
            }

            if (prevAct != action.move && Act == action.move) { // Just began moving, play sound effect
                audioSource.Stop();
                audioSource.clip = terrainWalk;
                audioSource.Play();
            }

            if (Act == action.idle && currOneShotTime <= 0) {
                audioSource.Stop();
            }

            if (isGrounded() == false) { // Stop playing walk sound while in air
                audioSource.Stop();
            }

            //if(Act == action.idle){
            if(prevAct == action.jump && (isGrounded() == false || jumpTime > 0)){
                //Debug.Log("Runs jump override code");
                Act = action.jump;
            }
            else if(prevAct != action.jump && isGrounded() == false && currCoyoteTime <= 0){
                //Debug.Log("Runs coyote time code");
                coyoteTimeActivator = true;
                Act = action.jump;
            }

            if (isGrounded() && jumpTime <= 0){ // Check if grounded to have appropriate animation, also has timer to avoid immediate grounding
                anim.SetBool("Jump", false);
            }

            if (Input.GetButtonDown("Jump") && (isGrounded() || currCoyoteTime > 0)) // Jump
            {
                //Debug.Log("Runs basic jump code");
                coyoteTimeActivator = false;
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                anim.SetBool("Jump", true);
                Act = action.jump;
                jumpTime = 0.25f;
            }
            else if (Input.GetButton("Jump") && isStick) // Jump off of wall/ceiling
            {
                //Debug.Log("In jump bit");
                coyoteTimeActivator = false;
                if (isStickCeiling)
                {
                    rb.velocity = new Vector2(rb.velocity.x, -1.0f);
                }
                else
                {
                    //Debug.Log("Jump bit for wall");
                    rb.velocity = new Vector2(1.0f, jumpForce);
                }
                anim.SetBool("Jump", true);
                Act = action.jump;
                jumpTime = 0.25f;
            }
            else if (isGrounded() == false && coyoteTimeActivator == true){ // Coyote time
                //Debug.Log("Gets in coyote time activator");
                coyoteTimeActivator = false;
                currCoyoteTime = coyoteTime;
            }

            if(isGrounded()){
                // Place Platforms
                if (Input.GetKeyDown(KeyCode.LeftShift)) {
                    holdKeyTimer = Time.time;
                }
                else if (Input.GetKey(KeyCode.LeftShift)) {
                    if (Time.time - holdKeyTimer > holdKeyDur) {
                        //Debug.Log("Can Place");
                        platformCraft.tryingToPlacePlat = true;
                        Vector2 mousePosition = Camera.main.ScreenToWorldPoint (Input.mousePosition);

                        if (platformToPlaceSet == false) {
                            SetPlatformToCraft(mousePosition, platformCraft.GetCurrentCraftYarn(), platformCraft.GetCurrentCraftPlatform());
                            platformToPlaceSet = true;
                            Debug.Log("set platform: " + platformToPlaceSet);
                        }
                        PreviewPlatform(mousePosition);
                        
                        if (Input.GetMouseButtonDown(0) && checkMaterial(platformCraft.GetCurrentCraftYarn()) > 0) {
                            Place(platformCraft.GetCurrentCraftYarn(), platformCraft.GetCurrentCraftPlatform());
                            //audioSource.PlayOneShot(errorSFX, 1.0f);
                        }  
                        else if(Input.GetMouseButtonDown(0) && checkMaterial(platformCraft.GetCurrentCraftYarn()) == 0){
                            Debug.Log("Error sfx");
                            audioSource.PlayOneShot(errorSFX, 1.0f);
                            currOneShotTime = errorSFX.length;
                        }
                    }
                }
                // if the player was trying to previously place a platform
                else if (Input.GetKeyUp(KeyCode.LeftShift) && platformCraft.tryingToPlacePlat) {
                    //Debug.Log("Stop Place");
                    platformCraft.tryingToPlacePlat = false;
                    platformToPlaceSet = false;
                    Destroy(currentPlatformToPlace);
                    currentPlatformToPlace = null;
                    Debug.Log("set platform: " + platformToPlaceSet);
                }

                else if(Input.GetButtonDown("Fire3") && !Input.GetKeyDown(KeyCode.LeftShift)){
                //else if(Input.GetButtonDown("Fire3")){ // Attacking, can set to be only on the ground if wanted
                    anim.SetBool("Attack", true);
                    //Debug.Log("Attack bool 2");
                    int attackNum = UnityEngine.Random.Range(1, 4);
                    switch(attackNum){
                        case 1:
                            //Debug.Log("Attack bool 2");
                            audioSource.PlayOneShot(attackSFX1, 1.0f);
                            currOneShotTime = attackSFX1.length;
                            break;
                        case 2:
                            //Debug.Log("Attack bool 2");
                            audioSource.PlayOneShot(attackSFX2, 1.0f);
                            currOneShotTime = attackSFX2.length;
                            break;
                        case 3:
                            //Debug.Log("Attack bool 2");
                            audioSource.PlayOneShot(attackSFX3, 1.0f);
                            currOneShotTime = attackSFX3.length;
                            break;
                        default:
                            Debug.Log("Invalid attack randomization.");
                            break;
                    }
                    
                    Act = action.attack;
                    ifAttacking = true;
                    canMove = false;
                    attackTimer = attackTime;
                    //Debug.Log(direction);
                    // Check which direction to attack in
                    //if(direction == Direction.Right){
                    Attack_Right_Hitbox.SetActive(true);
                }
            }
        }
        else {
            //float dirX = Input.GetAxisRaw("Horizontal");
            rb.velocity = Vector2.zero;
            anim.SetBool("Move", false);
            Act = action.idle;
            //audioSource.Stop();
            //audioSource.clip = terrainWalk
        }
    }

    public bool isGrounded(){ // Check if jumpable ground is below the player.
        //Debug.Log(Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround));
        //print(Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Physics2D.gravity, .1f, jumpableGround));
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, -transform.up, .1f, jumpableGround);
    }

    public void ChangeHealth(int amount) 
    {
        // if take damage
        if (amount < 0) {
            //anim.SetBool("Hurt", true);
            if (playerIfInvincible) {
                return;
            }

            playerIfInvincible = true;
            playerInvincibleTimer = playerTimeInvincible;
        }

        // ensures health does not go above or below min/max
        curHealth = Mathf.Clamp(curHealth + amount, 0, maxHealth);
        //Debug.Log(curHealth + "/" + maxHealth);

        if (curHealth == 2) {
            hearts[0].sprite = damageHeart;
        }
        if (curHealth == 1) {
            hearts[1].sprite = damageHeart;
        }
        // if dead
        if (curHealth == 0) {
            hearts[2].sprite = damageHeart;
            die();
        }
    }

    public void die(){ // Where player death is handled, will have animation and respawn later
        Debug.Log("Death occurs");
        anim.SetBool("Death", true);
        //rb.bodyType = RigidbodyType2D.Static;
        //Invoke("Respawn", 3);
        Invoke("Respawn", 1);
        //Respawn();
    }

    private void Respawn(){
        anim.SetBool("Death", false);
        rb.transform.position = SpawnPoint.transform.position;
        rb.bodyType = RigidbodyType2D.Dynamic;
        curHealth = maxHealth;
        for (int i = 0; i < hearts.Count; i++) {
            hearts[i].sprite = fullHeart;
        }
    }

    public int checkMaterial(YarnType yarnType){
        if (yarnType == YarnType.STANDARD) {
            return standard_material_count;
        }
        else if (yarnType == YarnType.BOUNCY) {
            return bouncy_material_count;
        }
        else if (yarnType == YarnType.STICKY) {
            return sticky_material_count;
        }
        else {
            return material_count;
        }
    }

    public void ChangeMaterialCount(int amount, YarnType yarnType, EnemyType enemyType) 
    {
        // no material lost if invincible
        // if take damage
        if (amount < 0 && enemyType != EnemyType.NONE) {
            if (materialIfInvincible) {
                //Debug.Log(amount + " " + yarnType + " " + bouncy_material_count);
                return;
            }

            materialIfInvincible = true;
            materialInvincibleTimer = materialTimeInvincible;
        }
        //Debug.Log(yarnType);
        

        if (yarnType == YarnType.STANDARD && standard_material_count >= 0) {
            //Debug.Log(amount + " " + yarnType);
            // ensures material_count does not go above or below min/max
            material_count = Mathf.Clamp(material_count + amount, 0, 100);
            //materialCount.text = "" + material_count;
            materialCount.text = returnNumberText(material_count);
            
            standard_material_count = Mathf.Clamp(standard_material_count + amount, 0, 100);
            //standardMaterialCount.text = "" + standard_material_count;
            standardMaterialCount.text = returnNumberText(standard_material_count);
        }
        else if (yarnType == YarnType.BOUNCY && bouncy_material_count >= 0) {
            //Debug.Log(amount + " " + yarnType);
            // ensures material_count does not go above or below min/max
            material_count = Mathf.Clamp(material_count + amount, 0, 100);
            //materialCount.text = "" + material_count;
            materialCount.text = returnNumberText(material_count);
            
            bouncy_material_count = Mathf.Clamp(bouncy_material_count + amount, 0, 100);
            //bouncyMaterialCount.text = "" + bouncy_material_count;
            bouncyMaterialCount.text = returnNumberText(bouncy_material_count);
        }
        else if (yarnType == YarnType.STICKY && sticky_material_count >= 0) {
            // ensures material_count does not go above or below min/max
            material_count = Mathf.Clamp(material_count + amount, 0, 100);
            //materialCount.text = "" + material_count;
            materialCount.text = returnNumberText(material_count);
            
            sticky_material_count = Mathf.Clamp(sticky_material_count + amount, 0, 100);
            //stickyMaterialCount.text = "" + sticky_material_count;
            stickyMaterialCount.text = returnNumberText(sticky_material_count);
        }
    }

    public void incrementMaterial(YarnType yarnType){
        material_count++;
        //materialCount.text = "" + material_count;
        materialCount.text = returnNumberText(material_count);

        
        if (yarnType == YarnType.STANDARD) {
            standard_material_count++;
            //standardMaterialCount.text = "" + standard_material_count;
            standardMaterialCount.text = returnNumberText(standard_material_count);
        }
        else if (yarnType == YarnType.BOUNCY) {
            bouncy_material_count++;
            //bouncyMaterialCount.text = "" + bouncy_material_count;
            bouncyMaterialCount.text = returnNumberText(bouncy_material_count);
        }
        else if (yarnType == YarnType.STICKY) {
            sticky_material_count++;
            //stickyMaterialCount.text = "" + sticky_material_count;
            stickyMaterialCount.text = returnNumberText(sticky_material_count);
        }
    }

    public void decrementMaterial(YarnType yarnType){
        if(material_count > 0){
            material_count--;
            //materialCount.text = "" + material_count;
            materialCount.text = returnNumberText(material_count);
            
            if (yarnType == YarnType.STANDARD) {
                standard_material_count--;
                //standardMaterialCount.text = "" + standard_material_count;
                standardMaterialCount.text = returnNumberText(standard_material_count);
            }
            else if (yarnType == YarnType.BOUNCY) {
                bouncy_material_count--;
                //bouncyMaterialCount.text = "" + bouncy_material_count;
                bouncyMaterialCount.text = returnNumberText(bouncy_material_count);
            }
            else if (yarnType == YarnType.STICKY) {
                sticky_material_count--;
                //stickyMaterialCount.text = "" + sticky_material_count;
                stickyMaterialCount.text = returnNumberText(sticky_material_count);
            }
        }
    }
    
    public void Collect(YarnType yarnType){
        // if the player isn't trying to place a platform
        if (!platformCraft.tryingToPlacePlat) {
            incrementMaterial(yarnType);
            rb.bodyType = RigidbodyType2D.Static;
            ifCollecting = true;
            collectTimer = collectTime;
            //stitchSoundEffect.Play();
            audioSource.PlayOneShot(collectSFX, 1f);
            if(yarnType == YarnType.STANDARD){
                anim.SetBool("Stitch_Normal", true);
            }
            else if(yarnType == YarnType.STICKY){
                anim.SetBool("Stitch_Sticky", true);
            }
            else if(yarnType == YarnType.BOUNCY){
                anim.SetBool("Stitch_Bouncy", true);
            }
            //isCollecting = true;
            Act = action.collect;
        }
    }

    void SetPlatformToCraft (Vector3 mousePosition, YarnType yarnType, PlatformType platformType) {
        BoxCollider2D collPlatStandard = null;
        PolygonCollider2D collPlatTriangle = null;
        CircleCollider2D collPlatDonut = null;

        if (yarnType == YarnType.STANDARD) {
            if (platformType == PlatformType.STANDARD) {
                currentPlatformToPlace = Instantiate(platformPrefab, mousePosition, Quaternion.identity);
                collPlatStandard = currentPlatformToPlace.GetComponent<BoxCollider2D>();
            }
            else if (platformType == PlatformType.TRIANGLE) {
                currentPlatformToPlace = Instantiate(trianglePlatformPrefab, mousePosition, Quaternion.identity);
                collPlatTriangle = currentPlatformToPlace.GetComponent<PolygonCollider2D>();
            }
            else if (platformType == PlatformType.DONUT) {
                currentPlatformToPlace = Instantiate(donutPlatformPrefab, mousePosition, Quaternion.identity);
                collPlatDonut = currentPlatformToPlace.GetComponent<CircleCollider2D>();
            }
        }
        else if (yarnType == YarnType.BOUNCY) {
            if (platformType == PlatformType.STANDARD) {
                currentPlatformToPlace = Instantiate(bouncyPlatformPrefab, mousePosition, Quaternion.identity);
                collPlatStandard = currentPlatformToPlace.GetComponent<BoxCollider2D>();
            }
            else if (platformType == PlatformType.TRIANGLE) {
                currentPlatformToPlace = Instantiate(bouncyTrianglePlatformPrefab, mousePosition, Quaternion.identity);
                collPlatTriangle = currentPlatformToPlace.GetComponent<PolygonCollider2D>();
            }
            else if (platformType == PlatformType.DONUT) {
                currentPlatformToPlace = Instantiate(bouncyDonutPlatformPrefab, mousePosition, Quaternion.identity);
                collPlatDonut = currentPlatformToPlace.GetComponent<CircleCollider2D>();
            }
        }
        else if (yarnType == YarnType.STICKY) {
            if (platformType == PlatformType.STANDARD) {
                currentPlatformToPlace = Instantiate(stickyPlatformPrefab, mousePosition, Quaternion.identity);
                collPlatStandard = currentPlatformToPlace.GetComponent<BoxCollider2D>();
            }
            else if (platformType == PlatformType.TRIANGLE) {
                currentPlatformToPlace = Instantiate(stickyTrianglePlatformPrefab, mousePosition, Quaternion.identity);
                collPlatTriangle = currentPlatformToPlace.GetComponent<PolygonCollider2D>();
            }
            else if (platformType == PlatformType.DONUT) {
                currentPlatformToPlace = Instantiate(stickyDonutPlatformPrefab, mousePosition, Quaternion.identity);
                collPlatDonut = currentPlatformToPlace.GetComponent<CircleCollider2D>();
            }
        }

        if (currentPlatformToPlace != null) {
            Debug.Log(currentPlatformToPlace.name);
            //BoxCollider2D collPlat = currentPlatformToPlace.GetComponent<BoxCollider2D>();
            //collPlat.enabled = false;
            //collPlat.isTrigger = true;

            if (collPlatStandard != null) {
                collPlatStandard.isTrigger = true;
            }
            else if (collPlatTriangle != null) {
                collPlatTriangle.isTrigger = true;
            }
            else if (collPlatDonut != null) {
                collPlatDonut.isTrigger = true;
            }

            //Debug.Log(collPlat.enabled);
            rbPlat = currentPlatformToPlace.GetComponent<Rigidbody2D>();
            //rbPlat.bodyType = RigidbodyType2D.Dynamic;
            //rbPlat.gravityScale = 0;
            SpriteRenderer spriteRendererPlat = currentPlatformToPlace.GetComponent<SpriteRenderer>();
            spriteRendererPlat.color = new Color(1f, 1f, 1f, platformTransparency);
        }
    }

    void PreviewPlatform(Vector3 mousePosition) {
        if (currentPlatformToPlace != null) {
            //Debug.Log("previewing platform");
            Vector2 position = Vector2.Lerp(currentPlatformToPlace.transform.position, mousePosition, platformSpeed);
            rbPlat.MovePosition(position);
        }
    }

    public void Place(YarnType yarnType, PlatformType platformType){
        decrementMaterial(yarnType);
        rb.bodyType = RigidbodyType2D.Static;
        ifCollecting = true;
        collectTimer = collectTime;
        //stitchSoundEffect.Play();
        audioSource.PlayOneShot(platformPlace, 1f);
        if(yarnType == YarnType.STANDARD){
            anim.SetBool("Stitch_Normal", true);
        }
        else if(yarnType == YarnType.STICKY){
            anim.SetBool("Stitch_Sticky", true);
        }
        else if(yarnType == YarnType.BOUNCY){
            anim.SetBool("Stitch_Bouncy", true);
        }
        //isCollecting = true;
        Act = action.collect;

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint (Input.mousePosition);
                
        if (yarnType == YarnType.STANDARD) {
            if (platformType == PlatformType.STANDARD) {
                GameObject Platform = Instantiate(platformPrefab, mousePosition, Quaternion.identity);
                Animator platAnim = Platform.GetComponent<Animator>();
                platAnim.SetBool("Being_placed", true);
            }
            else if (platformType == PlatformType.TRIANGLE) {
                GameObject Platform = Instantiate(trianglePlatformPrefab, mousePosition, Quaternion.identity);
                Animator platAnim = Platform.GetComponent<Animator>();
                platAnim.SetBool("Being_placed", true);
            }
            else if (platformType == PlatformType.DONUT) {
                GameObject Platform = Instantiate(donutPlatformPrefab, mousePosition, Quaternion.identity);
                Animator platAnim = Platform.GetComponent<Animator>();
                platAnim.SetBool("Being_placed", true);
            }
        }
        else if (yarnType == YarnType.BOUNCY) {
            if (platformType == PlatformType.STANDARD) {
                GameObject Platform = Instantiate(bouncyPlatformPrefab, mousePosition, Quaternion.identity);
                Animator platAnim = Platform.GetComponent<Animator>();
                platAnim.SetBool("Being_placed", true);
            }
            else if (platformType == PlatformType.TRIANGLE) {
                GameObject Platform = Instantiate(bouncyTrianglePlatformPrefab, mousePosition, Quaternion.identity);
                Animator platAnim = Platform.GetComponent<Animator>();
                platAnim.SetBool("Being_placed", true);
            }
            else if (platformType == PlatformType.DONUT) {
                GameObject Platform = Instantiate(bouncyDonutPlatformPrefab, mousePosition, Quaternion.identity);
                Animator platAnim = Platform.GetComponent<Animator>();
                platAnim.SetBool("Being_placed", true);
            }
        }        
        else if (yarnType == YarnType.STICKY) {
            if (platformType == PlatformType.STANDARD) {
                GameObject Platform = Instantiate(stickyPlatformPrefab, mousePosition, Quaternion.identity);
            }
            else if (platformType == PlatformType.TRIANGLE) {
                GameObject Platform = Instantiate(stickyTrianglePlatformPrefab, mousePosition, Quaternion.identity);
            }
            else if (platformType == PlatformType.DONUT) {
                GameObject Platform = Instantiate(stickyDonutPlatformPrefab, mousePosition, Quaternion.identity);
            }
        }
        
        Destroy(currentPlatformToPlace);
        currentPlatformToPlace = null;
    }

    public void Unravel(YarnType yarnType){
        incrementMaterial(yarnType);
        rb.bodyType = RigidbodyType2D.Static;
        ifCollecting = true;
        collectTimer = collectTime;
        //stitchSoundEffect.Play();
        audioSource.PlayOneShot(knitSFX, 1f);
        if(yarnType == YarnType.STANDARD){
            anim.SetBool("Stitch_Normal", true);
        }
        else if(yarnType == YarnType.STICKY){
            anim.SetBool("Stitch_Sticky", true);
        }
        else if(yarnType == YarnType.BOUNCY){
            anim.SetBool("Stitch_Bouncy", true);
        }
        //isCollecting = true;
        Act = action.collect;
    }

    public void changeMoveSpeed(float factor){ // Ajdusts move speed when on certain platforms
        moveSpeed = moveSpeed * factor;
    }
    public void changeJumpHeight(float factor){ // Adjusts jump height when on certain platforms
        jumpForce = jumpForce * factor;
    }

    public void Flip(){ // Flip animation
        animScale = transform.localScale;
        animScale.x *= -1;
        transform.localScale = animScale;
    }

    public void Stick(Vector2 newDown, bool ceiling)
    {
        //Debug.Log("Gets in stick");
        //rb.AddForce(newDown);
        gravityForce = newDown * 9.8f;
        //Debug.Log("New gravity:" + newDown);
        //Debug.DrawLine(transform.position, transform.position - transform.up, Color.white);
        //Physics2D.gravity = newDown * 9.8f;
        //transform.rotation *= Quaternion.FromToRotation(-transform.up, newDown);
        //transform.up = -newDown;
        isStick = true;
        isStickCeiling = ceiling;
        rb.velocity = new Vector2(0f, 0f);
        if(isStickCeiling){
            anim.SetBool("Ceiling_stick", true);
        }
        else{
            anim.SetBool("Wall_stick", true);
        }
    }

    public void Unstick(){
        //transform.rotation = Quaternion.identity;
        Debug.Log("Unsticks");
        gravityForce = defaultGravityForce;
        isStick = false;
        isStickCeiling = false;
        anim.SetBool("Wall_stick", false);
        anim.SetBool("Ceiling_stick", false);
    }
    public void PlaceOnPredef(GameObject outline)
    {
        decrementMaterial(YarnType.STICKY);
        GameObject Platform = Instantiate(stickyPlatformPrefab, outline.transform.position, outline.transform.rotation);
    }
    
    string returnNumberText(int num) {
        string numText = null;

        if (num == 0) {
            numText = "<sprite name=\"0\">";
        }
        else if (num == 1) {
            numText = "<sprite name=\"1\">";
        }
        else if (num == 2) {
            numText = "<sprite name=\"2\">";
        }
        else if (num == 3) {
            numText = "<sprite name=\"3\">";
        }
        else if (num == 4) {
            numText = "<sprite name=\"4\">";
        }
        else if (num == 5) {
            numText = "<sprite name=\"5\">";
        }
        else if (num == 6) {
            numText = "<sprite name=\"6\">";
        }
        else if (num == 7) {
            numText = "<sprite name=\"7\">";
        }
        else if (num == 8) {
            numText = "<sprite name=\"8\">";
        }
        else if (num == 9) {
            numText = "<sprite name=\"9\">";
        }
        else if (num == 10) {
            numText = "<sprite name=\"1\"><sprite name=\"0\">";
        }
        else if (num == 11) {
            numText = "<sprite name=\"1\"><sprite name=\"1\">";
        }
        else if (num == 12) {
            numText = "<sprite name=\"1\"><sprite name=\"2\">";
        }
        else if (num == 13) {
            numText = "<sprite name=\"1\"><sprite name=\"3\">";
        }
        else if (num == 14) {
            numText = "<sprite name=\"1\"><sprite name=\"4\">";
        }
        else if (num == 15) {
            numText = "<sprite name=\"1\"><sprite name=\"5\">";
        }
        else if (num == 16) {
            numText = "<sprite name=\"1\"><sprite name=\"6\">";
        }
        else if (num == 17) {
            numText = "<sprite name=\"1\"><sprite name=\"7\">";
        }
        else if (num == 18) {
            numText = "<sprite name=\"1\"><sprite name=\"8\">";
        }
        else if (num == 19) {
            numText = "<sprite name=\"1\"><sprite name=\"9\">";
        }
        else if (num == 20) {
            numText = "<sprite name=\"2\"><sprite name=\"0\">";
        }

        return numText;
    }
}
