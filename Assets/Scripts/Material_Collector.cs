using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Material_Collector : MonoBehaviour
{
    private CircleCollider2D cb;
    public bool playerInArea;
    private bool canCollect;
    private Renderer render;
    
    
    // Start is called before the first frame update
    void Start()
    {
        cb = GetComponent<CircleCollider2D>();
        canCollect = true;
        render = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Debug.Log("In area");
            if(Input.GetButtonDown("Fire1") && canCollect){
                player.incrementMaterial();
                canCollect = false;
                Debug.Log("Collected Material");
                render.material.color = new Color(0, 0, 0);
            }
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
}
