using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YarnController : MonoBehaviour
{
    public enum YarnType {
    NONE, 
    STANDARD,
    BOUNCY,
    STICKY,
    TOTAL
    }

    [SerializeField] YarnType yarnType;

    public void SetYarnType(YarnType newYarnType) {
        yarnType = newYarnType;
    }

    public YarnType GetYarnType() {
        return yarnType;
    }

    /*
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    */
}
