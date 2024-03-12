using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rope_Controller : MonoBehaviour
{

    public GameObject hookShooter;

    private SpringJoint2D hook;

    public int maxHookFrameCount;
    private int hookFrameCount;

    public LineRenderer lineRenderer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0)){
            Fire();
        }
    }

    void LateUpdate()
    {
        if(hook != null){
            Debug.Log("Rope shows");
            lineRenderer.enabled = true;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, hookShooter.transform.position);
            lineRenderer.SetPosition(1, hook.connectedAnchor);
        }
        else{
            lineRenderer.enabled = false;
        }
    }

    void FixedUpdate(){
        if(hook != null){
            hookFrameCount++;
            if(hookFrameCount > maxHookFrameCount){
                GameObject.DestroyImmediate(hook);
                hookFrameCount = 0;
            }
        }
    }

    void Fire(){
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint (Input.mousePosition);
        Vector3 position = hookShooter.transform.position;
        Vector3 direction = mousePosition - position;

        RaycastHit2D hit = Physics2D.Raycast(position, direction, Mathf.Infinity);
        if(hit.collider != null){
            SpringJoint2D newHook = hookShooter.AddComponent<SpringJoint2D>();
            newHook.enableCollision = false;
            newHook.frequency = .2f;
            newHook.connectedAnchor = hit.point;
            newHook.enabled = true;

            GameObject.DestroyImmediate(hook);
            hook = newHook;
            hookFrameCount = 0;
        }
    }
}
