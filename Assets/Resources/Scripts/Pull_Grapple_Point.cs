using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pull_Grapple_Point : MonoBehaviour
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

    public void Grabbed()
    {
        //Debug.Log("Grabbed runs");
        anim.SetBool("Grabbed", true);
    }

    public void Released()
    {
        anim.SetBool("Grabbed", false);
    }

    public void OnJointBreak2D(Joint2D joint)
    {
        Debug.Log("Break");
    }
}
