using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform_remove : MonoBehaviour
{
    private BoxCollider2D coll;
    private Renderer render;
    public bool playerInArea;

    private bool isSolid;

    YarnController yarnController;

    [SerializeField] private GameObject indicator;
    // Start is called before the first frame update
    void Start()
    {
        coll = GetComponent<BoxCollider2D>();
        render = GetComponent<Renderer>();
        indicator.SetActive(false);
        isSolid = true;
        coll.enabled = true;

        yarnController = GetComponent<YarnController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            if(Input.GetButtonDown("Fire2") && isSolid == true && player.isGrounded()){
                player.Unravel(yarnController.GetYarnType());
                coll.enabled = false;
                render.enabled = false;
                isSolid = false;
                indicator.SetActive(false);
            }
            else if(Input.GetButtonDown("Fire1") && player.checkMaterial(YarnType.TOTAL) > 0 && isSolid == false && player.isGrounded()){
                player.Place(yarnController.GetYarnType(), PlatformType.NONE);
                coll.enabled = true;
                render.enabled = true;
                isSolid = true;
                indicator.SetActive(false);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
            indicator.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            playerInArea = false;
            indicator.SetActive(false);
        }
    }
}
