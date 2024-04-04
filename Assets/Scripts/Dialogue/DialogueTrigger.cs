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
    public DialogueController dialogueController;
    public GameObject dialogueBox;
    public Player_Movement player;
    [SerializeField] GameObject indicator;
    public Message[] messages;
    //int curMsgIndex;
    bool playerInArea = false;
    bool canCompleteQuest = false;
    bool questComplete = false;
    public float sinceQuestCompletTime = 1f;
    float sinceQuestCompleteTimer;
    bool canToggleDialogue = false;

    SpriteRenderer spriteRenderer;
    //public Actor[] actors;
    bool canForwardDialogue = true;
    public bool getCanForwardDialogue() {
        return canForwardDialogue;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
        //curMsgIndex = 0;
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartDialogue();
    }

    
    // Update is called once per frame
    void Update()
    {
        if (playerInArea && canCompleteQuest) {
            if(Input.GetButtonDown("Fire1")){
                //player.decrementMaterial(YarnController.YarnType.STICKY);
                //player.Place(YarnController.YarnType.STANDARD);
                player.ChangeMaterialCount(-1 * messages[dialogueController.getCurrentMessageIndex()].itemAmount, messages[dialogueController.getCurrentMessageIndex()].yarnType);
                player.rb.bodyType = RigidbodyType2D.Static;
                player.ifCollecting = true;
                player.collectTimer = player.collectTime;
                player.stitchSoundEffect.Play();
                player.anim.SetBool("Collecting", true);
                //isCollecting = true;
                player.Act = Player_Movement.action.collect;

                spriteRenderer.color = Color.white;
                questComplete = true;
                //dialogueBox.SetActive(false);
                dialogueController.NextMessage();
                sinceQuestCompleteTimer = sinceQuestCompletTime;
                indicator.SetActive(false);
            }
        }

        if (questComplete && sinceQuestCompleteTimer > 0) {
            sinceQuestCompleteTimer -= Time.deltaTime;
            if (sinceQuestCompleteTimer < 0) {
                canToggleDialogue = true;
            }
        }
    }

    public void StartDialogue() {
        //FindObjectOfType<DialogueController>().OpenDialogue(messages);
        dialogueController.OpenDialogue(messages);
    }
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player")) {
            playerInArea = true;

            if (!questComplete) {
                dialogueBox.SetActive(true);
            }
            /*
            else {
                dialogueBox.SetActive(false);
            }
            */
        } 
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!questComplete) {
            if(other.CompareTag("Player")) {
                if (messages[dialogueController.getCurrentMessageIndex()].itemAmount <= player.checkMaterial(messages[dialogueController.getCurrentMessageIndex()].yarnType)) {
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

            // delay deactivation so player can read "thank you" message
            if (questComplete && canToggleDialogue) {
                dialogueBox.SetActive(false);
                indicator.SetActive(false);
            } 
            else if (!questComplete) {
                dialogueBox.SetActive(false);
                indicator.SetActive(false);
            }
        }
    }
}

[Serializable]
public class Message{
    //public int actorID;
    //public string speaker;
    public string message;
    public Sprite neededItem;
    public YarnType yarnType;
    public int itemAmount = 0;
    /*
    public Sprite neededYarn;
    public YarnType yarnType;
    public int yarnAmount = 0;
    public Sprite neededKeyItem;
    public int keyItemAmount = 0;
    */
    public QuestItem[] neededItems;
}

public class QuestItem {
    public Sprite itemSprite = null;
    public YarnType yarnType = YarnType.NONE;
    public int itemAmount = 0;
}

/*
[Serializable]
public class Actor {
    public string name;
    public Sprite sprite;
}
*/