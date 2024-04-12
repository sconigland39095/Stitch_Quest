using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] GameObject inventoryScreen;
    bool inventoryUp = false;
    // Player Inventory for Key Items
    //public List<GameObject> keyItemInventory = new List<GameObject>();
    public List<Slot> keyItemInventory = new List<Slot>();
    public List<Inventory_Slot> uiSlots = new List<Inventory_Slot>();

    // Start is called before the first frame update
    void Start()
    {
        inventoryScreen.SetActive(false);

        // Set Up Inventory
        for (int i = 0; i < 6; i++) {
            Slot itemSlot = new Slot();
            keyItemInventory.Add(itemSlot);
            /*
            Inventory_Slot slot = new Inventory_Slot();
            uiSlots.Add(slot);
            */
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Tab)) {
            // if inventory is up, put it down
            if(inventoryUp) {
                inventoryUp = false;
                inventoryScreen.SetActive(false);
            }
            else {
                inventoryUp = true;
                inventoryScreen.SetActive(true);
            }
        }
    }

    public void AddItem(Sprite icon, ItemType itemType) {
        int indexCount = 0;

        // adding to existing item stack
        foreach(Slot slot in keyItemInventory) {
            if (slot.itemType == itemType) {
                slot.AddItem(icon, itemType);
                uiSlots[indexCount].SetItem(slot);
                return;
            }
            indexCount += 1;
        }

        indexCount = 0;
        // adding to empty slot
        foreach(Slot slot in keyItemInventory) {
            if (slot.itemType == ItemType.NONE) {
                slot.AddItem(icon, itemType);
                uiSlots[indexCount].SetItem(slot);
                return;
            }
            indexCount += 1;
        }
    }

    public void SubtractItem(ItemType item, int amount) {
        //foreach (Slot slot in slots) {
        for (int i = 0; i < keyItemInventory.Count; i++) {
            if (keyItemInventory[i].itemType == item) {
                keyItemInventory[i].count -= amount;
                uiSlots[i].SetItem(keyItemInventory[i]);

                // if brought to empty, reset slot
                if (keyItemInventory[i].count <= 0) {
                    keyItemInventory[i].SetEmpty();
                    uiSlots[i].SetEmpty();
                }
            }
        }
    }
}

[System.Serializable]
public class Slot {
    //public GameObject item;
    public Sprite itemIcon;
    public ItemType itemType;
    public int count;

    // Constructor
    public Slot() {
        //item = null;
        itemIcon = null;
        itemType = ItemType.NONE;
        count = 0;
    }
    public void AddItem(Sprite icon, ItemType itemType) {
        //this.item = item;
        this.itemIcon = icon;
        this.itemType = itemType;
        count += 1;
    }
    public void SetEmpty() {
        //item = null;
        itemIcon = null;
        itemType = ItemType.NONE;
        count = 0;
    }
}