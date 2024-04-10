using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Collectibles : MonoBehaviour
{
    public CollectableType type;
    public Sprite icon;
    /*
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    */

    // Make Collectable (for crafting system)
    public Collectibles(CollectableType type, Sprite icon) {
        this.type = type;
        this.icon = icon;
    }

    // For items dropped by harvestable game objects (e.g. bark & sap)
    void OnTriggerEnter2D(Collider2D other) {
        //Debug.Log(other + " just entered " + this.name);

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null) {
            //player.inventory.playerInventory.AddCollectable(this);
            Destroy(this.gameObject);
        }
    }
}

public enum CollectableType {
    // 0, 1, 2, etc...
    // The Actual Collectables
    NONE, 
    TREE_HAND, TREE_AXE,
    PUZZLE_MOLE,

    // The Craftables
    AXE,
    HERBONIC,
    LOVE
}
