using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Cinemachine;

/*
Goals:
~ Store list of dialogue that will be displayed in hierarchy order
    ~ Each message consists of the text & who speaking it
~ Store list of all actors taking part in convo
*/
public class DialogueTrigger : MonoBehaviour
{
    public NPCType npcType;
    public DialogueController dialogueController;
    // how many times can this converstaion take place
    public int triggerTimes = 1;
    BoxCollider2D coll;
    Animator anim;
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
    public void setCanForwardDialogue(bool boolean) {
        canForwardDialogue = boolean;
    }
    public CinemachineVirtualCamera virtualCamera;
    public Transform boss;
    public GameObject bossDialogueBox;
    
    // Start is called before the first frame update
    void Start()
    {
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        //curMsgIndex = 0;
        spriteRenderer = GetComponent<SpriteRenderer>();
        //StartDialogue();

        if (bossDialogueBox != null) {
            bossDialogueBox.SetActive(false);
        }
        else {
            dialogueBox.SetActive(false);
            StartDialogue();
        }
    }

    
    // Update is called once per frame
    void Update()
    {
        if (playerInArea && canCompleteQuest) {
            if(Input.GetButtonDown("Fire1")){
                //player.decrementMaterial(YarnController.YarnType.STICKY);
                //player.Place(YarnController.YarnType.STANDARD);
                foreach (QuestItem questItem in messages[dialogueController.getCurrentMessageIndex()].neededItems) {
                    // removing yarn
                    if (questItem.yarnType != YarnType.NONE) {
                        player.ChangeMaterialCount(-1 * questItem.itemAmount, questItem.yarnType, EnemyType.NONE);
                        //Debug.Log(questItem.itemAmount + " " + questItem.yarnType);
                    }
                    // removing key item
                    else {
                        player.playerInventory.SubtractItem(questItem.itemType, questItem.itemAmount);
                        //foreach (string inventoryItemName in player.keyItemInventory) {
                            //if (inventoryItemName == questItem.itemName) {
                                //player.keyItemInventory.Remove(inventoryItemName);
                            //}
                        //}
                    }
                }
                
                player.rb.bodyType = RigidbodyType2D.Static;
                player.ifCollecting = true;
                player.collectTimer = player.collectTime;
                //player.stitchSoundEffect.Play();
                player.anim.SetBool("Collecting", true);
                //isCollecting = true;
                player.Act = Player_Movement.action.collect;

                //spriteRenderer.color = Color.white;
                anim.SetBool("isHealed", true);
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
        if(other.CompareTag("Player") && coll.IsTouching(player.coll)) {
            playerInArea = true;

            if (npcType == NPCType.BOSS && triggerTimes > 0) {
                StartDialogue();
                triggerTimes -= 1;
            }
            else if (npcType != NPCType.BOSS) {
                if (!questComplete) {
                    dialogueBox.SetActive(true);
                }
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (npcType != NPCType.BOSS) {
            if (!questComplete) {
                if(other.CompareTag("Player")) {
                    int curItemListCount = 0;
                    int maxItemListCount = messages[dialogueController.getCurrentMessageIndex()].neededItems.Length;
                    List<bool> inventoryCheckList = new List<bool>();
                    for (int i = 0; i < maxItemListCount; i++) {
                        inventoryCheckList.Add(false);
                    }
                    bool hasNeededItems = true;

                    foreach (QuestItem questItem in messages[dialogueController.getCurrentMessageIndex()].neededItems) {
                        // if checking the yarn amount request
                        if (questItem.yarnType != YarnType.NONE) {
                            // if the player don't have enough yarn of a specfic type
                            //Debug.Log(questItem.itemAmount + " " + player.checkMaterial(questItem.yarnType));
                            if (player.checkMaterial(questItem.yarnType) >= questItem.itemAmount) {
                                //Debug.Log("item trigger");
                                inventoryCheckList[curItemListCount] = true;
                                //hasNeededItems = false;
                            }
                            //Debug.Log(hasNeededItems);
                        }
                        // if checking the key item request
                        else {
                            //hasNeededItems = false;
                            //int itemCounter = 0;
                            foreach (Slot inventoryItem in player.playerInventory.keyItemInventory) {
                                if (inventoryItem.itemType == questItem.itemType & inventoryItem.count >= questItem.itemAmount) {
                                    //Debug.Log("item trigger - key");
                                    //hasNeededItems = true;
                                    //itemCounter += 1;
                                    //inventoryCheckList[curItemListCount] = true;
                                    inventoryCheckList[curItemListCount] = true; 
                                }
                            }
                            /*
                            if (itemCounter >= questItem.itemAmount) {
                                inventoryCheckList[curItemListCount] = true; 
                            }
                            */
                        }
                        curItemListCount += 1;
                    }

                    foreach (bool boolean in inventoryCheckList) {
                        if (boolean == false) {
                            hasNeededItems = false;
                        }
                    }

                    //if (messages[dialogueController.getCurrentMessageIndex()].itemAmount <= player.checkMaterial(messages[dialogueController.getCurrentMessageIndex()].yarnType)) {
                    if (hasNeededItems) {
                        indicator.SetActive(true);
                        canCompleteQuest = true;
                    }
                }
            }
            else {
                indicator.SetActive(false);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (npcType != NPCType.BOSS) {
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
}

public enum NPCType {
    NONE,
    QUEST,
    BOSS
}

[Serializable]
public class Message{
    public int actorID = -1;
    //public string speaker;
    public string message;
    public QuestItem[] neededItems;
}

[Serializable]
public class QuestItem {
    //public string itemName = null;
    //public Sprite itemSprite = null;
    public GameObject item = null;
    public ItemType itemType = ItemType.NONE;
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