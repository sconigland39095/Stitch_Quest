using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    public DialogueTrigger dialogueTrigger;
    public SpriteRenderer neededItem;
    //public TextMeshPro actorName;
    public TextMeshPro messageText;
    public RectTransform dialogueBox;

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
        /*
        if (Input.GetKeyDown(KeyCode.KeypadEnter) && isActive) {
            NextMessage();
        }
        */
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
        messageText.text = msgToDisplay.message;
        //actorName.text = currentActors[curMsgIndex].name;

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
            }
        }
    }
}
