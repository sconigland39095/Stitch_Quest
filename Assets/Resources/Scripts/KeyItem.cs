using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyItem : MonoBehaviour
{

    BoxCollider2D collision;

    // Start is called before the first frame update
    void Start()
    {
        collision = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player") && other.GetComponent<BoxCollider2D>().IsTouching(collision))
        {
            Player_Movement player = other.GetComponent<Player_Movement>();
            player.keyItemInventory.Add(this.gameObject.name);
            Destroy(this.gameObject);
        }
    }
}
