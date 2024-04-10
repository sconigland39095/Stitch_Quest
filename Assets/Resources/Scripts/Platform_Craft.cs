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
                yarnLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelBouncy.png", typeof(Sprite));
                // Center Image - bouncy
                centerYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconMint.png", typeof(Sprite));
                // Right Image - sticky
                rightYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconYellow.png", typeof(Sprite));
                // Left Image - standard
                leftYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIcon.png", typeof(Sprite));
            
                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Right Image - Donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Left Image - Standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Right Image - Standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Left Image - Triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                }
            }
            else if (curYarnType == YarnType.BOUNCY) {
                curYarnType = YarnType.STICKY;
                yarnLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelSticky.png", typeof(Sprite));
                // Center Image - sticky
                centerYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconYellow.png", typeof(Sprite));
                // Right Image - standard
                rightYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIcon.png", typeof(Sprite));
                // Left Image - bouncy
                leftYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconMint.png", typeof(Sprite));

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Right Image - Donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Left Image - Standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Right Image - Standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Left Image - Triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                }            
            }
            else if (curYarnType == YarnType.STICKY) {
                curYarnType = YarnType.STANDARD;
                yarnLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelNormalColor.png", typeof(Sprite)); 
                // Center Image - standard
                centerYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIcon.png", typeof(Sprite));
                // Right Image - bouncy
                rightYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconMint.png", typeof(Sprite));
                // Left Image - sticky
                leftYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconYellow.png", typeof(Sprite));

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Right Image - Donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Left Image - Standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Right Image - Standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Left Image - Triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                }  
            }

            //Debug.Log(curYarnType);
        }

        // Yarn Rotation - Left
        else if (Input.GetKeyDown(KeyCode.PageUp)) {
            if (curYarnType == YarnType.STANDARD) {
                curYarnType = YarnType.STICKY;
                yarnLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelSticky.png", typeof(Sprite));
                // Center Image - sticky
                centerYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconYellow.png", typeof(Sprite));
                // Right Image - standard
                rightYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIcon.png", typeof(Sprite));
                // Left Image - bouncy
                leftYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconMint.png", typeof(Sprite));

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Right Image - Donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Left Image - Standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Right Image - Standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Left Image - Triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                }
            }
            else if (curYarnType == YarnType.BOUNCY) {
                curYarnType = YarnType.STANDARD;
                yarnLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelNormalColor.png", typeof(Sprite));
                // Center Image - standard
                centerYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIcon.png", typeof(Sprite));
                // Right Image - bouncy
                rightYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconMint.png", typeof(Sprite));
                // Left Image - sticky
                leftYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconYellow.png", typeof(Sprite));

                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Right Image - Donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Left Image - Standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Right Image - Standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Left Image - Triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                }
            }
            else if (curYarnType == YarnType.STICKY) {
                curYarnType = YarnType.BOUNCY;
                yarnLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelBouncy.png", typeof(Sprite));
                // Center Image - bouncy
                centerYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconMint.png", typeof(Sprite));
                // Right Image - sticky
                rightYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIconYellow.png", typeof(Sprite));
                // Left Image - standard
                leftYarnImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/YarnCountIcon.png", typeof(Sprite));
            
                // current center platform
                if (curPlatformType == PlatformType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.TRIANGLE) {
                    // Center Image - Triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Right Image - Donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Left Image - Standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                }
                else if (curPlatformType == PlatformType.DONUT) {
                    // Center Image - Donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Right Image - Standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Left Image - Triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                }
            }

            //Debug.Log(curYarnType);
        }



        // Platform Rotation - Right
        if (Input.GetKeyDown(KeyCode.DownArrow)) {
            if (curPlatformType == PlatformType.STANDARD) {
                curPlatformType = PlatformType.TRIANGLE;
                platformLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelTriangle.png", typeof(Sprite));

                if (curYarnType == YarnType.STANDARD) {    
                    // Center Image - triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Right Image - donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Left Image - standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Right Image - donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Left Image - standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Right Image - donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Left Image - standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                }
            }
            else if (curPlatformType == PlatformType.TRIANGLE) {
                curPlatformType = PlatformType.DONUT;
                platformLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelDonut.png", typeof(Sprite));

                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Right Image - standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Left Image - triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Right Image - standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Left Image - triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Right Image - standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Left Image - triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                }
            }

            else if (curPlatformType == PlatformType.DONUT) {
                curPlatformType = PlatformType.STANDARD;
                platformLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelNormalShape.png", typeof(Sprite));
                
                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                }
            }

            //Debug.Log(curPlatformType);
        }

        // Platform Rotation - Left
        else if (Input.GetKeyDown(KeyCode.UpArrow)) {
            if (curPlatformType == PlatformType.STANDARD) {
                curPlatformType = PlatformType.DONUT;
                platformLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelDonut.png", typeof(Sprite));

                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Right Image - standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Left Image - triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Right Image - standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Left Image - triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - donut
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Right Image - standard
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Left Image - triangle
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                }
            }
            else if (curPlatformType == PlatformType.TRIANGLE) {
                curPlatformType = PlatformType.STANDARD;
                platformLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelNormalShape.png", typeof(Sprite));
                
                if (curYarnType == YarnType.STANDARD) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - standard
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                    // Right Image - triangle
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Left Image - donut
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                }
            }
            else if (curPlatformType == PlatformType.DONUT) {
                curPlatformType = PlatformType.TRIANGLE;
                platformLabel.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/UI/LabelTriangle.png", typeof(Sprite));

                if (curYarnType == YarnType.STANDARD) {    
                    // Center Image - triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatform.png", typeof(Sprite));
                    // Right Image - donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatform.png", typeof(Sprite));
                    // Left Image - standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatform.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.BOUNCY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformMint.png", typeof(Sprite));
                    // Right Image - donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformMint.png", typeof(Sprite));
                    // Left Image - standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformMint.png", typeof(Sprite));
                }
                else if (curYarnType == YarnType.STICKY) {
                    // Center Image - triangle
                    centerPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/TrianglePlatformYellow.png", typeof(Sprite));
                    // Right Image - donut
                    rightPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/DonutPlatformYellow.png", typeof(Sprite));
                    // Left Image - standard
                    leftPlatformImg.sprite = (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Sprites/Level Assets/YarnPlatformYellow.png", typeof(Sprite));
                }
            }

            //Debug.Log(curPlatformType);
        }
    }
}
