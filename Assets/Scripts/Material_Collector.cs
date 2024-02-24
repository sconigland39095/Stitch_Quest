using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Material_Collector : MonoBehaviour
{
    
    private CircleCollider2D cb;
    public bool playerInArea;
    private bool canCollect;
    private Renderer render;

    [SerializeField] private GameObject indicator;
    
    
    // Start is called before the first frame update
    void Start()
    {
        cb = GetComponent<CircleCollider2D>();
        canCollect = true;
        render = GetComponent<Renderer>();
        indicator.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInArea){
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            //Debug.Log("In area");
            if(Input.GetButtonDown("Fire1") && canCollect && player.isGrounded()){
                player.Collect();
                canCollect = false;
                //Debug.Log("Collected Material");
                indicator.SetActive(false);
                render.material.color = new Color(0, 0, 0);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && canCollect)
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
