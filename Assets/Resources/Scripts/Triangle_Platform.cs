using System.Collections;
using System.Collections.Generic;
//using UnityEditor.UI;
using UnityEngine;

public class Triangle_Platform : MonoBehaviour
{
    private PolygonCollider2D coll;
    private Renderer render;
    public bool playerInArea;

    private bool isSolid;

    YarnController yarnController;

    AudioSource audioSource;

    [SerializeField] public AudioClip collide1;

    //[SerializeField] private GameObject indicator;

    [SerializeField] private GameObject selfPlatform;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        coll = GetComponent<PolygonCollider2D>();
        render = GetComponent<Renderer>();
        //indicator.SetActive(false);
        isSolid = true;
        coll.enabled = true;
        render.enabled = true;

        yarnController = GetComponent<YarnController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            /*if(Input.GetButtonDown("Fire1") && player.checkMaterial() > 0 && isSolid == false && player.isGrounded()){
                player.Place();
                coll.enabled = true;
                render.enabled = true;
                isSolid = true;
                indicator.SetActive(false);
            }*/
            if(Input.GetButtonDown("Fire2") && isSolid == true && player.isGrounded()){
                player.Unravel(yarnController.GetYarnType());
                coll.enabled = false;
                render.enabled = false;
                isSolid = false;
                player.interactIndicator.SetActive(false);
                GameObject.DestroyImmediate(selfPlatform);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            playerInArea = true;
            player.interactIndicator.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            playerInArea = false;
            player.interactIndicator.SetActive(false);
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
}
