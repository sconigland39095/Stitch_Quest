using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Note: Code in this bit was made based on instructions provided in this video: https://www.youtube.com/watch?v=TB9RKZrgGXY
// Code was still modified and is actively being modified
public class Rope_Controller : MonoBehaviour
{

    [SerializeField] float HookFrequency;

    [SerializeField] float HookDampeningRatio;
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
        else if(Input.GetMouseButtonDown(1)){ // Right click to remove hook
            hookFrameCount = maxHookFrameCount;
        }
    }

    void LateUpdate()
    {
        if(hook != null){
            //Debug.Log("Rope shows");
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

        LayerMask ground = LayerMask.GetMask("Ground");

        RaycastHit2D hit = Physics2D.Raycast(position, direction, 10.0f, ground); //ensures it only grapples to ground
        Debug.Log(hit);
        if(hit.collider != null){
            SpringJoint2D newHook = hookShooter.AddComponent<SpringJoint2D>();
            newHook.enableCollision = true;
            newHook.frequency = HookFrequency;
            newHook.dampingRatio = HookDampeningRatio;
            newHook.connectedAnchor = hit.point;
            newHook.autoConfigureDistance = true;
            
            newHook.enabled = true;

            GameObject.DestroyImmediate(hook);
            hook = newHook;
            hookFrameCount = 0;
        }
    }
}
