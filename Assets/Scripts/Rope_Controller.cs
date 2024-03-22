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

    RaycastHit2D hit;

    public bool hitObject;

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
            lineRenderer.enabled = true;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, hookShooter.transform.position);
            if(hitObject == true){
                lineRenderer.SetPosition(1, hook.connectedAnchor + hook.connectedBody.position);
            }
            else{
                hook.connectedAnchor = hit.point;
                lineRenderer.SetPosition(1, hook.connectedAnchor);
            }
            //hook.connectedAnchor = hit.point;
            //hook.distance = 1;
            //Debug.Log("Rope shows");
            
            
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

        hit = Physics2D.Raycast(position, direction, 10.0f, ground); //ensures it only grapples to ground
        
        //Debug.Log(hit.transform.name);
        if (hit.collider != null)
        {
            SpringJoint2D newHook = hookShooter.AddComponent<SpringJoint2D>();
            newHook.enableCollision = true;
            newHook.frequency = HookFrequency;
            newHook.dampingRatio = HookDampeningRatio;
            if (hit.transform.gameObject.CompareTag("Object") == true) // Hits an object and connects to it
            {
                hitObject = true;
                //Debug.Log("Hits object");
                newHook.connectedBody = hit.transform.gameObject.GetComponent<Rigidbody2D>();
                //Debug.Log(hit.transform.gameObject.GetComponent<Rigidbody2D>());
                newHook.connectedAnchor = Vector2.zero;
                //newHook.distance = 1;
            }
            else { // Hits terrain and connects to point
                hitObject = false;
                //Debug.Log("Else bit runs");
                newHook.connectedAnchor = hit.point;
            }
            newHook.autoConfigureDistance = true;
            
            
            newHook.enabled = true;

            GameObject.DestroyImmediate(hook);
            hook = newHook;
            hookFrameCount = 0;
        }
    }
}
