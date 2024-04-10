using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] Image platformLabel;
    [SerializeField] Image centerPlatformImg;
    [SerializeField] Image rightPlatformImg;
    [SerializeField] Image leftPlatformImg;
    [SerializeField] Image yarnLabel;
    [SerializeField] Image centerYarnImg;
    [SerializeField] Image rightYarnImg;
    [SerializeField] Image leftYarnImg;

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
        // Yarn Rotation - Right
        if (Input.GetKeyDown(KeyCode.PageDown)) {
            if (curYarnType == YarnType.STANDARD) {
                curYarnType = YarnType.BOUNCY;
                yarnLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelBouncy.png");
                // Center Image - bouncy
                centerYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconMint.png");
                // Right Image - sticky
                rightYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconYellow.png");
                // Left Image - standard
                leftYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIcon.png");
            
                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Right Image - Donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Left Image - Standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Right Image - Standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Left Image - Triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                }
            }
            else if (curYarnType == YarnType.BOUNCY) {
                curYarnType = YarnType.STICKY;
                yarnLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelSticky.png");
                // Center Image - sticky
                centerYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconYellow.png");
                // Right Image - standard
                rightYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIcon.png");
                // Left Image - bouncy
                leftYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconMint.png");

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Right Image - Donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Left Image - Standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Right Image - Standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Left Image - Triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                }            
            }
            else if (curYarnType == YarnType.STICKY) {
                curYarnType = YarnType.STANDARD;
                yarnLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelNormalColor.png"); 
                // Center Image - standard
                centerYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIcon.png");
                // Right Image - bouncy
                rightYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconMint.png");
                // Left Image - sticky
                leftYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconYellow.png");

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Right Image - Donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Left Image - Standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Right Image - Standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Left Image - Triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                }  
            }

            //Debug.Log(curYarnType);
        }

        // Yarn Rotation - Left
        else if (Input.GetKeyDown(KeyCode.PageUp)) {
            if (curYarnType == YarnType.STANDARD) {
                curYarnType = YarnType.STICKY;
                yarnLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelSticky.png");
                // Center Image - sticky
                centerYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconYellow.png");
                // Right Image - standard
                rightYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIcon.png");
                // Left Image - bouncy
                leftYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconMint.png");

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Right Image - Donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Left Image - Standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Right Image - Standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Left Image - Triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                }
            }
            else if (curYarnType == YarnType.BOUNCY) {
                curYarnType = YarnType.STANDARD;
                yarnLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelNormalColor.png");
                // Center Image - standard
                centerYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIcon.png");
                // Right Image - bouncy
                rightYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconMint.png");
                // Left Image - sticky
                leftYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconYellow.png");

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Right Image - Donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Left Image - Standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Right Image - Standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Left Image - Triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                }
            }
            else if (curYarnType == YarnType.STICKY) {
                curYarnType = YarnType.BOUNCY;
                yarnLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelBouncy.png");
                // Center Image - bouncy
                centerYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconMint.png");
                // Right Image - sticky
                rightYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIconYellow.png");
                // Left Image - standard
                leftYarnImg.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/YarnCountIcon.png");
            
                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Right Image - Donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Left Image - Standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Right Image - Standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Left Image - Triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                }
            }

            //Debug.Log(curYarnType);
        }



        // Platform Rotation - Right
        if (Input.GetKeyDown(KeyCode.DownArrow)) {
            if (curPlatformType == PlatformType.STANDARD) {
                curPlatformType = PlatformType.TRIANGLE;
                platformLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelTriangle.png");

                if (curYarnType == YarnType.STANDARD) {    
                    // Center Image - triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Right Image - donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Left Image - standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Right Image - donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Left Image - standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Right Image - donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Left Image - standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                }
            }
            else if (curPlatformType == PlatformType.TRIANGLE) {
                curPlatformType = PlatformType.DONUT;
                platformLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelDonut.png");

                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Right Image - standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Left Image - triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Right Image - standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Left Image - triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Right Image - standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Left Image - triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                }
            }

            else if (curPlatformType == PlatformType.DONUT) {
                curPlatformType = PlatformType.STANDARD;
                platformLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelNormalShape.png");
                
                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                }
            }

            //Debug.Log(curPlatformType);
        }

        // Platform Rotation - Left
        else if (Input.GetKeyDown(KeyCode.UpArrow)) {
            if (curPlatformType == PlatformType.STANDARD) {
                curPlatformType = PlatformType.DONUT;
                platformLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelDonut.png");

                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Right Image - standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Left Image - triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Right Image - standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Left Image - triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Right Image - standard
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Left Image - triangle
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                }
            }
            else if (curPlatformType == PlatformType.TRIANGLE) {
                curPlatformType = PlatformType.STANDARD;
                platformLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelNormalShape.png");
                
                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                    // Right Image - triangle
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Left Image - donut
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                }
            }
            else if (curPlatformType == PlatformType.DONUT) {
                curPlatformType = PlatformType.TRIANGLE;
                platformLabel.sprite = Resources.Load<Sprite>("Assets/Sprites/UI/LabelTriangle.png");

                if (curYarnType == YarnType.STANDARD) {    
                    // Center Image - triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatform.png");
                    // Right Image - donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatform.png");
                    // Left Image - standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatform.png");
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformMint.png");
                    // Right Image - donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformMint.png");
                    // Left Image - standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformMint.png");
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/TrianglePlatformYellow.png");
                    // Right Image - donut
                    rightPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/DonutPlatformYellow.png");
                    // Left Image - standard
                    leftPlatformImg.sprite = Resources.Load<Sprite>("Assets/Sprites/Level Assets/YarnPlatformYellow.png");
                }
            }

            //Debug.Log(curPlatformType);
        }
    }
}
