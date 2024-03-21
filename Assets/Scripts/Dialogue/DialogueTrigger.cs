using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/*
Goals:
~ Store list of dialogue that will be displayed in hierarchy order
    ~ Each message consists of the text & who speaking it
~ Store list of all actors taking part in convo
*/
public class DialogueTrigger : MonoBehaviour
{
    public GameObject dialogueBox;
    public Player_Movement player;
    [SerializeField] GameObject indicator;
    public Message[] messages;
    int curMsgIndex;
    bool playerInArea = false;
    bool canCompleteQuest = false;
    bool questComplete = false;
    SpriteRenderer spriteRenderer;
    //public Actor[] actors;
    
    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
        curMsgIndex = 0;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    
    // Update is called once per frame
    void Update()
    {
        if (playerInArea && canCompleteQuest) {
            if(Input.GetButtonDown("Fire1")){
                //player.decrementMaterial(YarnController.YarnType.STICKY);
                player.Place(YarnController.YarnType.STICKY);
                spriteRenderer.color = Color.white;
                questComplete = true;
                dialogueBox.SetActive(false);
                indicator.SetActive(false);
            }
        }
    }
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player")) {
            playerInArea = true;

            if (!questComplete) {
                dialogueBox.SetActive(true);
            }
            else {
                dialogueBox.SetActive(false);
            }
        } 
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!questComplete) {
            if(other.CompareTag("Player")) {
                if (messages[curMsgIndex].itemAmount <= player.checkMaterial()) {
                    indicator.SetActive(true);
                    canCompleteQuest = true;
                } 
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) {
            playerInArea = false;

            if(!questComplete) {
                dialogueBox.SetActive(false);
                indicator.SetActive(false);
            }
        }
    }
}

[Serializable]
public class Message{
    //public int actorID;
    public string speaker;
    public string message;
    public Sprite neededItem;
    public int itemAmount = 0;
}

/*
[Serializable]
public class Actor {
    public string name;
    public Sprite sprite;
}
*/