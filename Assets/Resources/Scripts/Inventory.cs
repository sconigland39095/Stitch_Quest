using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] GameObject inventoryScreen;
    bool inventoryUp = false;
    // Player Inventory for Key Items
    public List<string> keyItemInventory = new List<string>();

    // Start is called before the first frame update
    void Start()
    {
        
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
}
