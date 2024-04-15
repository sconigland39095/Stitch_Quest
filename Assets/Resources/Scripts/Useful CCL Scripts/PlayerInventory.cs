using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Rendering;
using UnityEngine;

// to see this class in Unity
[System.Serializable]
public class PlayerInventory
{
    // to see this class in Unity
    [System.Serializable]
    public class Slot {
        public CollectableType type;
        public int count;
        //public int maxAllowed;
        public Sprite icon;

        // Constructor
        public Slot() {
            type = CollectableType.NONE;
            count = 0;
        }

        //public bool CanAdd() {}
        public void AddItem(Collectibles item) {
            this.type = item.type;
            this.icon = item.icon;
            count += 1;
        }
        public void SetEmpty() {
            type = CollectableType.NONE;
            count = 0;
            icon = null;
        }
    }

    // an empty list that needs to be filled w/ slots
    public List<Slot> slots = new List<Slot>();
    public Inventory inventory;

    // Constructor
    public PlayerInventory(int numSlots) {
        for (int i = 0; i < numSlots; i++) {
           Slot slot = new Slot();
           slots.Add(slot);
        }
    }

    public void AddCollectable(Collectibles item) {
        // adding to stack of existing item
        foreach(Slot slot in slots) {
            if (slot.type == item.type) {
                slot.AddItem(item);
                return;
            }
        }

        // adding to empty slot
        foreach(Slot slot in slots) {
            if (slot.type == CollectableType.NONE) {
                slot.AddItem(item);
                return;
            }
        }
    }

    public void SubtractCollectable(Slot item, int amount) {
        //foreach (Slot slot in slots) {
        for (int i = 0; i < slots.Count; i++) {
            if (slots[i].type == item.type) {
                slots[i].count -= amount;

                // if brought to empty
                if (slots[i].count <= 0) {
                    //inventory.slots.Remove(inventory.slots[i]);
                    //inventory.slots.RemoveAt(i);
                    //slots.Remove(slots[i]);
                    slots[i].SetEmpty();
                }
            }
        }
    }
}
