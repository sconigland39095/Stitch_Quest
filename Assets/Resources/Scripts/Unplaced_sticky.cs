using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unplaced_sticky : MonoBehaviour
{
    private Renderer render;
    public bool playerInArea;
    [SerializeField] private GameObject selfPlatform;
    // Start is called before the first frame update
    void Start()
    {
        render = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInArea)
        {
            var player = GameObject.Find("Player").GetComponent<Player_Movement>();
            if (Input.GetButtonDown("Fire1") && player.isGrounded() && player.checkMaterial(YarnType.STICKY) > 0)
            {
                player.PlaceOnPredef(selfPlatform);
                GameObject.DestroyImmediate(selfPlatform);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger == false)
        {
            if (other.CompareTag("Player"))
            {
                var player = GameObject.Find("Player").GetComponent<Player_Movement>();
                playerInArea = true;
                player.interactIndicator.SetActive(true);
            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.isTrigger == false)
        {
            if (other.CompareTag("Player"))
            {

                var player = GameObject.Find("Player").GetComponent<Player_Movement>();
                playerInArea = false;
                player.interactIndicator.SetActive(false);
            }
        }
    }
}
