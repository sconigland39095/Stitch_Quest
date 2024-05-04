using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] Player_Movement player;
    [SerializeField] PlatformType keyPlatform;
    [SerializeField] YarnType keyYarn;
    [SerializeField] Sprite openSprite;
    SpriteRenderer spriteRenderer;
    //BoxCollider2D coll;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        //coll = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //void OnCollisionEnter2D(Collision2D other)
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);

        if (other.gameObject.CompareTag("Material")) {
            if (other.gameObject.GetComponent<SpriteRenderer>().color == new Color(1f, 1f, 1f, 1f)) {
                bool correctYarn = false;
                bool correctPlatform = false;

                // Correct Yarn Check
                YarnController yarnController = other.gameObject.GetComponent<YarnController>();
                if (yarnController != null) {
                    if (keyYarn == yarnController.GetYarnType()) {
                        correctYarn = true;
                    }
                }

                // Correct Platform Check
                if (keyPlatform == PlatformType.STANDARD) {
                    if (keyYarn == YarnType.STANDARD) {
                        Material_Platform materialPlatform = other.gameObject.GetComponent<Material_Platform>();
                        if (materialPlatform != null) {
                            correctPlatform = true;
                        }
                    }
                    else if (keyYarn == YarnType.BOUNCY) {
                        BouncyPlatform bouncyPlatform = other.gameObject.GetComponent<BouncyPlatform>();
                        if (bouncyPlatform != null) {
                            correctPlatform = true;
                        }
                    }
                    else if (keyYarn == YarnType.STICKY) {
                        StickyPlatform stickyPlatform = other.gameObject.GetComponent<StickyPlatform>();
                        if (stickyPlatform != null) {
                            correctPlatform = true;
                        }
                    }
                }
                else if (keyPlatform == PlatformType.TRIANGLE) {
                    Triangle_Platform trianglePlatform = other.gameObject.GetComponent<Triangle_Platform>();
                    if (trianglePlatform != null) {
                        correctPlatform = true;
                    }
                }
                else if (keyPlatform == PlatformType.DONUT) {
                    Donut_Platform donutPlatform = other.gameObject.GetComponent<Donut_Platform>();
                    if (donutPlatform != null) {
                        correctPlatform = true;
                    }
                }
                
                // The correct key (yarn + platform type) has been inserted
                if (correctYarn && correctPlatform) {
                    player.interactIndicator.SetActive(false);
                    player.doorJustUnlocked = true;
                    spriteRenderer.sprite = openSprite;
                    //coll.enabled = false;
                    Destroy(this.gameObject, 0.5f);
                    Destroy(other.gameObject);
                }  
            }
        }       
    }
}
