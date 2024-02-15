using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Material_Collector : MonoBehaviour
{
    private CircleCollider2D cb;
    public bool playerInArea;
    // Start is called before the first frame update
    void Start()
    {
        cb = GetComponent<CircleCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInArea)
        {
            Debug.Log("In area");
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInArea = false;
        }
    }
}
