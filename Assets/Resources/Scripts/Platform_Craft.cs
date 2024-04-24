using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public enum PlatformType {
    NONE, 
    STANDARD,
    TRIANGLE,
    DONUT
}

public class Platform_Craft : MonoBehaviour
{
    Player_Movement player;
    [SerializeField] GameObject platformUI;
    [SerializeField] GameObject yarnUI;
    [SerializeField] SpriteRenderer platformImage;
    [SerializeField] SpriteRenderer yarnImage;
    bool craftUp = false;
    public bool tryingToPlacePlat = false;
    public float platformXPosOffset = -1;
    public float platformYPosOffset = 1;
    public float yarnXPosOffset = 1;
    public float yarnYPosOffset = 1;

    // Yarn Rotation: standard -> bouncy -> sticky
    YarnType curYarnType = YarnType.STANDARD;
    public YarnType GetCurrentCraftYarn() {
        return curYarnType;
    }

    // Platform Rotation: standard -> triangle -> donut
    PlatformType curPlatformType = PlatformType.STANDARD;
    public PlatformType GetCurrentCraftPlatform() {
        return curPlatformType;
    }

    
    // Start is called before the first frame update
    void Start()
    {
        player = GetComponent<Player_Movement>();
        platformUI.SetActive(false);
        yarnUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // new platform craft position
        platformUI.transform.position = new UnityEngine.Vector2(player.transform.position.x + platformXPosOffset, player.transform.position.y + platformYPosOffset);

        // new yarn craft position
        yarnUI.transform.position = new UnityEngine.Vector2(player.transform.position.x + yarnXPosOffset, player.transform.position.y + yarnYPosOffset);
        
        // Toggle the craft screen, if the player isn't currently trying to place a platform
        if (Input.GetKeyUp(KeyCode.LeftShift) && !tryingToPlacePlat) {
            //Debug.Log("key down");
            // if craft is up, put it down
            if(craftUp) {
                craftUp = false;
                platformUI.SetActive(false);
                yarnUI.SetActive(false);
            }
            else {
                craftUp = true;
                platformUI.SetActive(true);
                yarnUI.SetActive(true);
            }
        }
        
        if (craftUp) {
            // Yarn Rotation - Right
            //if (Input.GetKeyDown(KeyCode.PageDown)) {
            if (Input.GetKeyDown(KeyCode.E)) {
                if (curYarnType == YarnType.STANDARD) {
                    curYarnType = YarnType.BOUNCY;
                    yarnImage.sprite = Resources.Load<Sprite>("Sprites/UI/ColorUI Bouncy");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    curYarnType = YarnType.STICKY;
                    yarnImage.sprite = Resources.Load<Sprite>("Sprites/UI/ColorUI Sticky");            
                }
                else if (curYarnType == YarnType.STICKY) {
                    curYarnType = YarnType.STANDARD;
                    yarnImage.sprite = Resources.Load<Sprite>("Sprites/UI/ColorUI Normal");
                }
            }

            // Platform Rotation - Right
            //if (Input.GetKeyDown(KeyCode.DownArrow)) {
            if (Input.GetKeyDown(KeyCode.Q)) {
                if (curPlatformType == PlatformType.STANDARD) {
                    curPlatformType = PlatformType.TRIANGLE;
                    platformImage.sprite = Resources.Load<Sprite>("Sprites/UI/PlatformUI Triangle");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    curPlatformType = PlatformType.DONUT;
                    platformImage.sprite = Resources.Load<Sprite>("Sprites/UI/PlatformUI Donut");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    curPlatformType = PlatformType.STANDARD;
                    platformImage.sprite = Resources.Load<Sprite>("Sprites/UI/PlatformUI Normal");
                }
            }
        }
    } 
}
