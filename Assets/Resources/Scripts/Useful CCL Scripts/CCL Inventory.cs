using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class CCLInventory : MonoBehaviour
{
    // Variables
    public PlayerController player;
    public PlayerInventory playerInventory;

    public GameObject inventoryPanel;
    // should match up with the slots in the player's inventory
    //public List<Slots_Invent> slots = new List<Slots_Invent>();
    bool inventoryUp;
    public bool GetInventoryUp() {
        return inventoryUp;
    }
    
    
    // Start is called before the first frame update
    void Start()
    {
        playerInventory = new PlayerInventory(12);

        inventoryPanel.SetActive(false);
        inventoryUp = false;
    }

    /*
    // Update is called once per frame
    void Update()
    {
    }
    */

    public void ToggleInventory() {
        // if not up, put it up
        if (!inventoryPanel.activeSelf) {
            inventoryPanel.SetActive(true);
            inventoryUp = true;
            //SetUp();
        }
        // if currently up, put it down
        else {
            inventoryPanel.SetActive(false);
            inventoryUp = false;
        }
    }

    // Setting up UI to mirror player's inventory
    /*
    void SetUp() {
        if (slots.Count == playerInventory.slots.Count) {
            for (int i = 0; i < slots.Count; i++) {
                // set up slot in UI
                if (playerInventory.slots[i].type != CollectableType.NONE) {
                    slots[i].SetItem(playerInventory.slots[i]);
                }
                else {
                    slots[i].SetEmpty();
                }
            }
        }
    }
    */
}
