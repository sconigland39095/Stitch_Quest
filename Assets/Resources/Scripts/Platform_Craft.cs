using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    [SerializeField] GameObject platformUI;
    [SerializeField] GameObject yarnUI;
    [SerializeField] Image platformLabel;
    [SerializeField] Image centerPlatformImg;
    [SerializeField] Image rightPlatformImg;
    [SerializeField] Image leftPlatformImg;
    [SerializeField] Image yarnLabel;
    [SerializeField] Image centerYarnImg;
    [SerializeField] Image rightYarnImg;
    [SerializeField] Image leftYarnImg;
    bool craftUp = true;
    public bool tryingToPlacePlat = false;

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

    /*
    // Start is called before the first frame update
    void Start()
    {
        
    }
    */

    // Update is called once per frame
    void Update()
    {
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
                    yarnLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelBouncy");
                    // Center Image - bouncy
                    centerYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconMint");
                    // Right Image - sticky
                    rightYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconYellow");
                    // Left Image - standard
                    leftYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIcon");
                
                    // current center platform
                    if (curPlatformType == PlatformType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                    }
                    else if (curPlatformType == PlatformType.TRIANGLE) {
                        // Center Image - Triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Right Image - Donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Left Image - Standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                    }
                    else if (curPlatformType == PlatformType.DONUT) {
                        // Center Image - Donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Right Image - Standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Left Image - Triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                    }
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    curYarnType = YarnType.STICKY;
                    yarnLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelSticky");
                    // Center Image - sticky
                    centerYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconYellow");
                    // Right Image - standard
                    rightYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIcon");
                    // Left Image - bouncy
                    leftYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconMint");

                    // current center platform
                    if (curPlatformType == PlatformType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                    }
                    else if (curPlatformType == PlatformType.TRIANGLE) {
                        // Center Image - Triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Right Image - Donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Left Image - Standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                    }
                    else if (curPlatformType == PlatformType.DONUT) {
                        // Center Image - Donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Right Image - Standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Left Image - Triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                    }            
                }
                else if (curYarnType == YarnType.STICKY) {
                    curYarnType = YarnType.STANDARD;
                    yarnLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelNormalColor"); 
                    // Center Image - standard
                    centerYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIcon");
                    // Right Image - bouncy
                    rightYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconMint");
                    // Left Image - sticky
                    leftYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconYellow");

                    // current center platform
                    if (curPlatformType == PlatformType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                    }
                    else if (curPlatformType == PlatformType.TRIANGLE) {
                        // Center Image - Triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Right Image - Donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Left Image - Standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                    }
                    else if (curPlatformType == PlatformType.DONUT) {
                        // Center Image - Donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Right Image - Standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Left Image - Triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                    }  
                }

                //Debug.Log(curYarnType);
            }
            /*
            // Yarn Rotation - Left
            else if (Input.GetKeyDown(KeyCode.PageUp)) {
                if (curYarnType == YarnType.STANDARD) {
                    curYarnType = YarnType.STICKY;
                    yarnLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelSticky");
                    // Center Image - sticky
                    centerYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconYellow");
                    // Right Image - standard
                    rightYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIcon");
                    // Left Image - bouncy
                    leftYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconMint");

                    // current center platform
                    if (curPlatformType == PlatformType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                    }
                    else if (curPlatformType == PlatformType.TRIANGLE) {
                        // Center Image - Triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Right Image - Donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Left Image - Standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                    }
                    else if (curPlatformType == PlatformType.DONUT) {
                        // Center Image - Donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Right Image - Standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Left Image - Triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                    }
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    curYarnType = YarnType.STANDARD;
                    yarnLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelNormalColor");
                    // Center Image - standard
                    centerYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIcon");
                    // Right Image - bouncy
                    rightYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconMint");
                    // Left Image - sticky
                    leftYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconYellow");

                    // current center platform
                    if (curPlatformType == PlatformType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                    }
                    else if (curPlatformType == PlatformType.TRIANGLE) {
                        // Center Image - Triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Right Image - Donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Left Image - Standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                    }
                    else if (curPlatformType == PlatformType.DONUT) {
                        // Center Image - Donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Right Image - Standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Left Image - Triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                    }
                }
                else if (curYarnType == YarnType.STICKY) {
                    curYarnType = YarnType.BOUNCY;
                    yarnLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelBouncy");
                    // Center Image - bouncy
                    centerYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconMint");
                    // Right Image - sticky
                    rightYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIconYellow");
                    // Left Image - standard
                    leftYarnImg.sprite = Resources.Load<Sprite>("Sprites/UI/YarnCountIcon");
                
                    // current center platform
                    if (curPlatformType == PlatformType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                    }
                    else if (curPlatformType == PlatformType.TRIANGLE) {
                        // Center Image - Triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Right Image - Donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Left Image - Standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                    }
                    else if (curPlatformType == PlatformType.DONUT) {
                        // Center Image - Donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Right Image - Standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Left Image - Triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                    }
                }

                //Debug.Log(curYarnType);
            }
            */


            // Platform Rotation - Right
            //if (Input.GetKeyDown(KeyCode.DownArrow)) {
            if (Input.GetKeyDown(KeyCode.Q)) {
                if (curPlatformType == PlatformType.STANDARD) {
                    curPlatformType = PlatformType.TRIANGLE;
                    platformLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelTriangle");

                    if (curYarnType == YarnType.STANDARD) {    
                        // Center Image - triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Right Image - donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Left Image - standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                    }
                    else if (curYarnType == YarnType.BOUNCY) {
                        // Center Image - triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Right Image - donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Left Image - standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                    }
                    else if (curYarnType == YarnType.STICKY) {
                        // Center Image - triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Right Image - donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Left Image - standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                    }
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    curPlatformType = PlatformType.DONUT;
                    platformLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelDonut");

                    if (curYarnType == YarnType.STANDARD) {
                        // Center Image - donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Right Image - standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Left Image - triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                    }
                    else if (curYarnType == YarnType.BOUNCY) {
                        // Center Image - donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Right Image - standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Left Image - triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                    }
                    else if (curYarnType == YarnType.STICKY) {
                        // Center Image - donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Right Image - standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Left Image - triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                    }
                }

                else if (curPlatformType == PlatformType.DONUT) {
                    curPlatformType = PlatformType.STANDARD;
                    platformLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelNormalShape");
                    
                    if (curYarnType == YarnType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                    }
                    else if (curYarnType == YarnType.BOUNCY) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                    }
                    else if (curYarnType == YarnType.STICKY) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                    }
                }

                //Debug.Log(curPlatformType);
            }
            /*
            // Platform Rotation - Left
            else if (Input.GetKeyDown(KeyCode.UpArrow)) {
                if (curPlatformType == PlatformType.STANDARD) {
                    curPlatformType = PlatformType.DONUT;
                    platformLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelDonut");

                    if (curYarnType == YarnType.STANDARD) {
                        // Center Image - donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Right Image - standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Left Image - triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                    }
                    else if (curYarnType == YarnType.BOUNCY) {
                        // Center Image - donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Right Image - standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Left Image - triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                    }
                    else if (curYarnType == YarnType.STICKY) {
                        // Center Image - donut
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Right Image - standard
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Left Image - triangle
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                    }
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    curPlatformType = PlatformType.STANDARD;
                    platformLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelNormalShape");
                    
                    if (curYarnType == YarnType.STANDARD) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                    }
                    else if (curYarnType == YarnType.BOUNCY) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                    }
                    else if (curYarnType == YarnType.STICKY) {
                        // Center Image - standard
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                        // Right Image - triangle
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Left Image - donut
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                    }
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    curPlatformType = PlatformType.TRIANGLE;
                    platformLabel.sprite = Resources.Load<Sprite>("Sprites/UI/LabelTriangle");

                    if (curYarnType == YarnType.STANDARD) {    
                        // Center Image - triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatform");
                        // Right Image - donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatform");
                        // Left Image - standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatform");
                    }
                    else if (curYarnType == YarnType.BOUNCY) {
                        // Center Image - triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformMint");
                        // Right Image - donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformMint");
                        // Left Image - standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformMint");
                    }
                    else if (curYarnType == YarnType.STICKY) {
                        // Center Image - triangle
                        centerPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/TrianglePlatformYellow");
                        // Right Image - donut
                        rightPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/DonutPlatformYellow");
                        // Left Image - standard
                        leftPlatformImg.sprite = Resources.Load<Sprite>("Sprites/Level Assets/YarnPlatformYellow");
                    }
                }
                //Debug.Log(curPlatformType);
            }
            */
        }
    } 
}
