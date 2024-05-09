using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Material_Collector : MonoBehaviour
{
    private CircleCollider2D cb;
    public bool playerInArea;
    private bool canCollect;
    private SpriteRenderer render;
    YarnController yarnController;
    // list of all colliders in a level
    Collider2D[] colliders;
    [SerializeField] private GameObject indicator;
    [SerializeField] private Sprite usedSprite;
    
    // Start is called before the first frame update
    void Start()
    {
        cb = GetComponent<CircleCollider2D>();
        canCollect = true;
        render = GetComponent<SpriteRenderer>();
        indicator.SetActive(false);
        yarnController = GetComponent<YarnController>();
        playerInArea = false;
        //colliders = FindObjectsOfType<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Debug.Log("In area");
            if(Input.GetButtonDown("Fire2") && canCollect && player.isGrounded()) {
                // if the player isn't trying to place a platform
                if (!player.platformCraft.tryingToPlacePlat) {
                    player.Collect(yarnController.GetYarnType());
                    canCollect = false;
                    //Debug.Log("Collected Material");
                    indicator.SetActive(false);
                    render.sprite = usedSprite;
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.isTrigger == false){
            if (other.CompareTag("Player") && canCollect)
            {
                playerInArea = true;
                indicator.SetActive(true);
            }
        }
    }
    void OnTriggerExit2D(Collider2D other){
        if(other.isTrigger == false){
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
                    indicator.SetActive(false);
                }
            }
        }
    }
}
