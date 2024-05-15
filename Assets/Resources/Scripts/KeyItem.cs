using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType {
        NONE, 
        YARN,
        BARN_PARTS,
        HAIR,
        PILLOW
}

public class KeyItem : MonoBehaviour
{
    BoxCollider2D collision;
    public Sprite sprite;
    public ItemType itemType;

    // Start is called before the first frame update
    void Start()
    {
        collision = GetComponent<BoxCollider2D>();
        //sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player") && other.GetComponent<BoxCollider2D>().IsTouching(collision))
        {
            Player_Movement player = other.GetComponent<Player_Movement>();
            player.playerInventory.AddItem(sprite, itemType);
            Destroy(this.gameObject);
        }
    }
}
