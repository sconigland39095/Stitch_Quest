using System.Collections;
using System.Collections.Generic;
//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class Inventory_Slot : MonoBehaviour
{
    public Image itemIcon;
    public TextMeshProUGUI countText;

    /*
    // Constructor
    public Inventory_Slot() {
        itemIcon = null;
        countText.text = "";
    }
    */

    //public bool CanAdd() {}
    public void SetItem(Slot item) {
        if (item != null) {
            itemIcon.sprite = item.itemIcon;
            itemIcon.color = new Color(1, 1, 1, 1);
            countText.text = item.count.ToString();
        }
    }

    public void SetEmpty() {
        itemIcon.sprite = null;
        itemIcon.color = new Color(1, 1, 1, 0);
        countText.text = "";
    }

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
}
