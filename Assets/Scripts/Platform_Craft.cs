using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlatformType {
    NONE, 
    STANDARD,
    TRIANGLE,
    DONUT
}

public class Platform_Craft : MonoBehaviour
{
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
        // Yarn Rotation
        if (Input.GetKeyDown(KeyCode.PageDown)) {
            if (curYarnType == YarnType.STANDARD) {
                curYarnType = YarnType.BOUNCY;
            }
            else if (curYarnType == YarnType.BOUNCY) {
                curYarnType = YarnType.STICKY;
            }
            else if (curYarnType == YarnType.STICKY) {
                curYarnType = YarnType.STANDARD;
            }

            Debug.Log(curYarnType);
        }
        else if (Input.GetKeyDown(KeyCode.PageUp)) {
            if (curYarnType == YarnType.STANDARD) {
                curYarnType = YarnType.STICKY;
            }
            else if (curYarnType == YarnType.BOUNCY) {
                curYarnType = YarnType.STANDARD;
            }
            else if (curYarnType == YarnType.STICKY) {
                curYarnType = YarnType.BOUNCY;
            }

            Debug.Log(curYarnType);
        }

        // Platform Rotation
        if (Input.GetKeyDown(KeyCode.DownArrow)) {
            if (curPlatformType == PlatformType.STANDARD) {
                curPlatformType = PlatformType.TRIANGLE;
            }
            else if (curPlatformType == PlatformType.TRIANGLE) {
                curPlatformType = PlatformType.DONUT;
            }
            else if (curPlatformType == PlatformType.DONUT) {
                curPlatformType = PlatformType.STANDARD;
            }

            Debug.Log(curPlatformType);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow)) {
            if (curPlatformType == PlatformType.STANDARD) {
                curPlatformType = PlatformType.DONUT;
            }
            else if (curPlatformType == PlatformType.TRIANGLE) {
                curPlatformType = PlatformType.STANDARD;
            }
            else if (curPlatformType == PlatformType.DONUT) {
                curPlatformType = PlatformType.TRIANGLE;
            }

            Debug.Log(curPlatformType);
        }
    }
}
