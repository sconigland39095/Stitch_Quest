using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyItem : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player"))
        {
            Player_Movement player = other.GetComponent<Player_Movement>();
            player.keyItemInventory.Add(this.gameObject.name);
            Destroy(this.gameObject);
        }
    }
}
