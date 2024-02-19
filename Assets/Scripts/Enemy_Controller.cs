using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Controller : MonoBehaviour
{

    public bool playerInArea;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Place attack animation here, figure out what enemy should do with group
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
        }
    }

    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            playerInArea = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision){
        var player = collision.gameObject.GetComponent<Player_Movement>();
        if(player != null) // Error checking
        {
            player.die();
        }
    }
}
