using System.Collections;
using System.Collections.Generic;
//using UnityEditor.UI;
using UnityEngine;

/*
    Base script for pull grapple point prefab. Simply insert the respective objects in the right places and move the spring joints accordingly.
    Currently just removes whatever object is referenced, may need a seperate script for other events.
*/
public class Pull_Grapple_Point : MonoBehaviour
{
    //public Animator anim;

    [SerializeField] private GameObject selfObject;

    [SerializeField] private GameObject objectToDestroy;

    private SpringJoint2D hook;

    [SerializeField] public LineRenderer lineRenderer;

    // Start is called before the first frame update
    void Start()
    {
        hook = GetComponent<SpringJoint2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void LateUpdate()
    {
        if(hook != null){ // Check for object still existing
            lineRenderer.enabled = true;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, selfObject.transform.position);
            lineRenderer.SetPosition(1, selfObject.GetComponent<SpringJoint2D>().connectedAnchor);
            //hook.connectedAnchor = hit.point;
            //hook.distance = 1;
            //Debug.Log("Rope shows");
            
            
        }
        else{
            lineRenderer.enabled = false;
        }
    }

    public void Grabbed()
    {
        //Debug.Log("Grabbed runs");
        //anim.SetBool("Grabbed", true);
    }

    public void Released()
    {
        //anim.SetBool("Grabbed", false);
    }

    public void OnJointBreak2D(Joint2D joint)
    {
        //Debug.Log("Break");
        Destroy(objectToDestroy);
        Destroy(selfObject);
    }
}
