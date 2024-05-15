using System.Collections;
using System.Collections.Generic;
//using UnityEditor.UI;
using UnityEngine;

public class Donut_Platform : MonoBehaviour
{
    private CircleCollider2D coll;
    private Renderer render;
    public bool playerInArea;

    private bool isSolid;

    YarnController yarnController;

    AudioSource audioSource;

    [SerializeField] public AudioClip collide1;

    Collider2D[] colliders;

    //[SerializeField] private GameObject indicator;

    [SerializeField] private GameObject selfPlatform;
    // Start is called before the first frame update
    bool dropDownButtonPressed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        coll = GetComponent<CircleCollider2D>();
        render = GetComponent<Renderer>();
        //indicator.SetActive(false);
        Debug.Log("Start runs");
        isSolid = true;
        coll.enabled = true;
        render.enabled = true;

        yarnController = GetComponent<YarnController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            //Debug.Log("Player in area");
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Debug.Log("Is solid: " + isSolid);
            //Debug.Log("Is grounded: " + player.isGrounded());
            //Debug.Log("Is firing: " + Input.GetButtonDown("Fire2"));
            /*if(Input.GetButtonDown("Fire1") && player.checkMaterial() > 0 && isSolid == false && player.isGrounded()){
                player.Place();
                coll.enabled = true;
                render.enabled = true;
                isSolid = true;
                indicator.SetActive(false);
            }*/
            if(Input.GetButtonDown("Fire2") && isSolid == true && player.isGrounded()){
                Debug.Log("Main unravel somehow runs");
                // if the player isn't trying to place a platform
                if (!player.platformCraft.tryingToPlacePlat) {
                    player.Unravel(yarnController.GetYarnType());
                    coll.enabled = false;
                    render.enabled = false;
                    isSolid = false;
                    player.interactIndicator.SetActive(false);
                    GameObject.DestroyImmediate(selfPlatform);
                }
            }

            // Drop Through Platforms Check
            if (Input.GetAxis("Vertical") < 0) {
                dropDownButtonPressed = true;
            }
            else {
                dropDownButtonPressed = false;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Enter trigger.");
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            playerInArea = true;
            player.interactIndicator.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            
            bool touchingAnyColliders = false;
            Player_Movement player = other.GetComponent<Player_Movement>();
            colliders = FindObjectsOfType<Collider2D>();
            
            foreach (Collider2D collider in colliders) {
                //Debug.Log(collider.gameObject.name);
                // check if the player is still touching a material tree collider.
                if (collider.gameObject.CompareTag("Material")) {
                    //Debug.Log(collider.gameObject.name + "is a material tree");
                    if (player.coll.IsTouching(collider)) {
                        touchingAnyColliders = true;
                    }
                }
            }
            
            if (!touchingAnyColliders) {
                playerInArea = false;
                player.interactIndicator.SetActive(false);
            }
            //Debug.Log("Exit trigger.");
            //var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            playerInArea = false;
            //player.interactIndicator.SetActive(false);
        }
    }

    void OnCollisionEnter2D(Collision2D other){
        //Debug.Log("enters collision");
        if (other.collider.CompareTag("Player"))
        {
            //var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            audioSource.PlayOneShot(collide1, 1f);
        }
    }

    void OnCollisionStay2D(Collision2D other) {
        Player_Movement player = other.gameObject.GetComponent<Player_Movement>();

        if (player != null && dropDownButtonPressed) {
            if (player.isGrounded() && player.coll.enabled) {
                //StartCoroutine(PlayerDropDown(player, 0.43f));
                StartCoroutine(PlayerDropDown(0.7f));
                //player.coll.isTrigger = true;
            }
        }
    }
    
    IEnumerator PlayerDropDown(float collDisableTime) {
        coll.enabled = false;
        yield return new WaitForSeconds(collDisableTime);
        coll.enabled = true;
    }
}
