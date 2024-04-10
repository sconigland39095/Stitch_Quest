using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grapple_Point_Controller : MonoBehaviour
{
    public Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Grabbed(){
        //Debug.Log("Grabbed runs");
        anim.SetBool("Grabbed", true);
    }

    public void Released(){
        anim.SetBool("Grabbed", false);
    }
}
