using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueController : MonoBehaviour
{
    public DialogueTrigger dialogueTrigger;
    public SpriteRenderer neededItem;
    //public TextMeshPro actorName;
    public TextMeshPro messageText;
    [SerializeField] TextMeshPro playerMessageText;
    [SerializeField] TextMeshPro bossMessageText;
    //public RectTransform dialogueBox;

    Message[] currentMessages;
    //Actor[] currentActors;
    int curMsgIndex = 0;
    public int getCurrentMessageIndex() {
        return curMsgIndex;
    }
    public bool isActive = false;
    [SerializeField] boss_behavior boss;

    /*
    float time = 5f;
    bool timerStart = false;
    float timer;
    */
    
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (dialogueTrigger.npcType == NPCType.BOSS && isActive) {
            if (dialogueTrigger.getCanForwardDialogue()) {
                dialogueTrigger.player.canMove = false;
                if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetMouseButtonDown(0)) {
                    NextMessage();
                }
            }
        }
        else if (dialogueTrigger.npcType == NPCType.BOSS && !isActive) {
            dialogueTrigger.player.canMove = true;
            dialogueTrigger.player.playerDialogueBox.SetActive(false);
            dialogueTrigger.bossDialogueBox.SetActive(false);
        }

        
        // Boss Dialogue Boss should follow him
        if (dialogueTrigger.bossDialogueBox != null) {
            dialogueTrigger.bossDialogueBox.transform.position = new UnityEngine.Vector2(boss.transform.position.x + 0.5f, boss.transform.position.y + 0.5f);
        }
        

        /*
        if (timerStart) {
            //Debug.Log(timer);
            timer -= Time.deltaTime;
            if (timer < 0) {
                Debug.Log("timer trigger");
                timerStart = false;
                dialogueTrigger.setCanForwardDialogue(true);
                
                //DisplayMessage();
                dialogueTrigger.player.canMove = false;
                NextMessage();
            }
        }
        */
        if (boss.endPhase1) {
            dialogueTrigger.setCanForwardDialogue(true);
            dialogueTrigger.player.canMove = false;
            NextMessage();
            // so this doesn't retrigger
            boss.endPhase1 = false;
        }
        else if (boss.endPhase2) {
            dialogueTrigger.setCanForwardDialogue(true);
            dialogueTrigger.player.canMove = false;
            NextMessage();
            // so this doesn't retrigger
            boss.endPhase2 = false;
        }
        else if (boss.bossDead) {
            dialogueTrigger.setCanForwardDialogue(true);
            dialogueTrigger.player.canMove = false;
            NextMessage();
            // so this doesn't retrigger
            boss.bossDead = false;
        }
    }

    public void OpenDialogue(Message[] messages) {
        currentMessages = messages;
        //currentActors = Actors;
        curMsgIndex = 0;
        isActive = true;
        DisplayMessage();
    }

    void DisplayMessage() {
        Message msgToDisplay = currentMessages[curMsgIndex];

        if (dialogueTrigger.npcType == NPCType.BOSS) {
            // 0 = Wimpa; 1 = Rippor
            if (currentMessages[curMsgIndex].actorID == 0) {
                dialogueTrigger.player.playerDialogueBox.SetActive(true);
                dialogueTrigger.bossDialogueBox.SetActive(false);
                playerMessageText.text = msgToDisplay.message;
                dialogueTrigger.virtualCamera.Follow = dialogueTrigger.player.transform;
            }
            else if (currentMessages[curMsgIndex].actorID == 1) {
                dialogueTrigger.player.playerDialogueBox.SetActive(false);
                dialogueTrigger.bossDialogueBox.SetActive(true);
                bossMessageText.text = msgToDisplay.message;
                dialogueTrigger.virtualCamera.Follow = dialogueTrigger.boss;
            }

            // If reach the following message line, trigger dialogue break
            if (currentMessages[curMsgIndex].message == "SKIP") {
                dialogueTrigger.setCanForwardDialogue(false);
                dialogueTrigger.virtualCamera.Follow = dialogueTrigger.player.transform;
                dialogueTrigger.player.canMove = true;
                dialogueTrigger.player.playerDialogueBox.SetActive(false);
                dialogueTrigger.bossDialogueBox.SetActive(false);

                //timerStart = true;
                //timer = time;
            }
        }
        else {
            messageText.text = msgToDisplay.message;
            //actorName.text = currentActors[curMsgIndex].name;
        }
    }

    public void NextMessage() {
        if (dialogueTrigger.getCanForwardDialogue()) {
            curMsgIndex++;
            if (curMsgIndex < currentMessages.Length) {
                DisplayMessage();
            }
            // conversation over
            else {
                isActive = false;
                dialogueTrigger.virtualCamera.Follow = dialogueTrigger.player.transform;
                //dialogueTrigger.triggerTimes -= 1;

                if (boss != null) {
                    SceneManager.LoadScene("Main Menu");
                }
            }
        }
    }
}
