using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

// Note: Code in this bit was made based on instructions provided in this video: https://www.youtube.com/watch?v=TB9RKZrgGXY
// Code was still modified and is actively being modified
public class Rope_Controller : MonoBehaviour
{
    Transform playerPosition;
    public Animator anim;
    [SerializeField] float HookFrequency;

    [SerializeField] float HookDampeningRatio;

    [SerializeField] string ValidGrappleLayer;

    [SerializeField] CircleCollider2D GrappleCircle;

    [SerializeField] CircleCollider2D GrappleIndicatorCircle;


    public List<Collider2D> GrapplePoints = new List<Collider2D>();
    public GameObject hookShooter;

    [SerializeField] float hookOffset;

    Vector3 hookFirePosition;

    private SpringJoint2D hook;

    public int maxHookFrameCount;
    private int hookFrameCount;

    RaycastHit2D hit;

    RaycastHit2D indicatorRange;

    RaycastHit2D lineOfSightCheck;

    public bool hitObject;

    public LineRenderer lineRenderer;

    [SerializeField] GameObject indicator;
    bool grappleInRange = false;
    [SerializeField] float maxDistFromGrapple = 100f;

    // Start is called before the first frame update
    void Start()
    {
        playerPosition = GetComponent<Transform>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        hookFirePosition = new Vector3(hookShooter.transform.position.x, hookShooter.transform.position.y + hookOffset, 0);
        GrappleCheck(false);

        if (grappleInRange) {
            // in range to grapple, trigger indicator
            indicator.SetActive(true);
        }
        else {
            // not in range of a grapple point so deactivate indicator
            indicator.SetActive(false);
        }
        
        // Hook
        //if(Input.GetMouseButtonDown(0)){
        if(Input.GetMouseButtonDown(1)){
            //Fire();
            GrappleCheck(true);
        }
        // UnHook
        //else if(Input.GetMouseButtonDown(1)){ // Right click to remove hook
        else if(Input.GetMouseButtonUp(1)){
            if(hit.transform != null){ // Check for object still existing
                if (hit.transform.gameObject.CompareTag("Object") == true){
                    hit.transform.gameObject.GetComponent<Grapple_Point_Controller>().Released();
                }
                else if(hit.transform.gameObject.CompareTag("Interactable") == true)
                {
                    hit.transform.gameObject.GetComponent<Pull_Grapple_Point>().Released();
                }
            }
            anim.SetBool("Swinging", false);
            hookFrameCount = maxHookFrameCount;
        }
    }

    void LateUpdate()
    {
        if(hook != null && hook.connectedBody != null){ // Check for object still existing
            lineRenderer.enabled = true;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, hookFirePosition);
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

    void GrappleCheck(bool tryingToFire) {
        //Vector3 mousePosition = Camera.main.ScreenToWorldPoint (Input.mousePosition);
        Vector2 position = hookFirePosition;
        //Vector3 direction = mousePosition - position;

        LayerMask grapplePoint = LayerMask.GetMask("Grapple Point");
        LayerMask ground = LayerMask.GetMask("Ground");
        //Debug.Log(LayerMask.LayerToName(grapplePoint));

        float closest = 10000;
        Collider2D closestPoint = null;
        for(int i = 0; i < GrapplePoints.Count; i++){ // Find closest grapple point
            float dist = Vector2.Distance(GrapplePoints[i].transform.position, position);
            lineOfSightCheck = Physics2D.Linecast(position, GrapplePoints[i].ClosestPoint(position), ground); // Line of sight check
            Vector2 direction = GrapplePoints[i].ClosestPoint(position) - position;
            hit = Physics2D.Raycast(position, direction, GrappleCircle.radius*2, grapplePoint); //check potential grapple
            indicatorRange = Physics2D.Raycast(position, direction, GrappleIndicatorCircle.radius*2, grapplePoint); //check potential grapple
            //Debug.DrawRay(hit.origin, hit.direction, Color.blue, 0.1f);
            //Debug.Log(lineOfSightCheck);
            //Debug.Log(hit.transform.name);
            //Debug.Log(lineOfSightCheck.transform.name);
            if (dist < closest && lineOfSightCheck.transform == null && hit.collider != null){
                //Debug.Log("hit works");
                closest = dist;
                closestPoint = GrapplePoints[i];
            }     
        }

        // Player is trying to grapple
        if (tryingToFire) {
            Fire(position, grapplePoint, closestPoint);
        }
        // Just checking if in range of a grapple point
        else {
            if (closestPoint != null) {
                float curDistFromGrapple = Vector2.Distance(closestPoint.transform.position, playerPosition.position);
                //Debug.Log(curDistFromGrapple);
                if (curDistFromGrapple > 1f) {
                    grappleInRange = true;
                }
            }
            else {
                grappleInRange = false;
            }
        }
    }

    void Fire(Vector2 position, LayerMask grapplePoint, Collider2D closestPoint){
        if(closestPoint != null){
            anim.SetBool("Swinging", true);
            //Debug.Log(closestPoint.ClosestPoint(position));
            //Debug.Log(position);
            Vector2 direction = closestPoint.ClosestPoint(position) - position;
            //Debug.Log(direction);
            //Vector2 DebugEndpoint = position + (direction.normalized*10.0f);
            //Debug.DrawLine(position, DebugEndpoint, Color.white, 10.0f);

            hit = Physics2D.Raycast(position, direction, 4.0f, grapplePoint); //ensures it only grapples to valid grapple points

            //Debug.Log(hit.transform.name);
            if (hit.collider != null)
            {
                //Debug.Log("Hits something");
                SpringJoint2D newHook = hookShooter.AddComponent<SpringJoint2D>();
                newHook.enableCollision = true;
                newHook.frequency = HookFrequency;
                newHook.dampingRatio = HookDampeningRatio;
                if (hit.transform.gameObject.CompareTag("Object") == true) // Hits an object and connects to it
                {
                    hitObject = true;
                    //Debug.Log("Hits object");
                    newHook.connectedBody = hit.transform.gameObject.GetComponent<Rigidbody2D>();
                    hit.transform.gameObject.GetComponent<Grapple_Point_Controller>().Grabbed();
                    //Debug.Log(hit.transform.gameObject.GetComponent<Rigidbody2D>());
                    newHook.connectedAnchor = Vector2.zero;
                    //newHook.distance = 1;
                }
                else if (hit.transform.gameObject.CompareTag("Interactable") == true) // Hits an interactable
                {
                    // Add check for player being grounded in this if statement
                    hitObject = true;
                    //Debug.Log("Hits object");
                    newHook.connectedBody = hit.transform.gameObject.GetComponent<Rigidbody2D>();
                    hit.transform.gameObject.GetComponent<Pull_Grapple_Point>().Grabbed();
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
    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log("Trigger enter");
        LayerMask layer = other.gameObject.layer;
        if (LayerMask.LayerToName(layer) == ValidGrappleLayer){
            GrapplePoints.Add(other);
        }
    }

    void OnTriggerExit2D(Collider2D other){
        if(GrapplePoints.Contains(other)){
            GrapplePoints.Remove(other);
        }
    }

    /*public void unhook(GameObject){
        if()
    }*/
}
