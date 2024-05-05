using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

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

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (dialogueTrigger.npcType == NPCType.BOSS && isActive) {
            dialogueTrigger.player.canMove = false;
            if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetMouseButtonDown(0)) {
                NextMessage();
            }
        }
        else if (dialogueTrigger.npcType == NPCType.BOSS && !isActive) {
            dialogueTrigger.player.canMove = true;
            dialogueTrigger.player.playerDialogueBox.SetActive(false);
            dialogueTrigger.bossDialogueBox.SetActive(false);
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
        }
        else {
            messageText.text = msgToDisplay.message;
            //actorName.text = currentActors[curMsgIndex].name;
        }
        
        /*
        if (msgToDisplay.neededItems != null) {
            neededItem.sprite = msgToDisplay.neededItems[0].itemSprite;
        }
        else {
            neededItem.sprite = null;
            neededItem.color = Color.white;
        }
        */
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
                dialogueTrigger.triggerTimes -= 1;
            }
        }
    }
}
