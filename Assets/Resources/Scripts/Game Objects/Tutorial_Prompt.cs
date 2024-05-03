using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tutorial_Prompt : MonoBehaviour
{
    [SerializeField] GameObject tutorialScreen;
    [SerializeField] TextMeshProUGUI displayText;
    [SerializeField] string messageToDisplay;
    BoxCollider2D coll;

    // Start is called before the first frame update
    void Start()
    {
        tutorialScreen.SetActive(false);
        displayText.text = "";
        coll = GetComponent<BoxCollider2D>();  
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Player_Movement player = other.GetComponent<Player_Movement>();
        if (player != null) {
            if (coll.IsTouching(player.coll)) {
                tutorialScreen.SetActive(true);
                displayText.text = messageToDisplay;
            } 
        } 
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Player_Movement player = other.GetComponent<Player_Movement>();
        if (player != null) {
            displayText.text = ""; 
            tutorialScreen.SetActive(false);
        } 
    }
}
