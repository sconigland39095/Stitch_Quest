using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background_Parallax : MonoBehaviour
{
    [SerializeField] Vector2 parallaxEffectMultiplier;
    public Transform cameraTransform;
    Vector3 prevCameraPos;
    float textureUnitSizeX;
    float textureUnitSizeY;
    
    // Start is called before the first frame update
    void Start()
    {
        //cameraTransform = Camera.main.transform;
        prevCameraPos = cameraTransform.position;
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = sprite.texture;
        textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
        textureUnitSizeY = texture.height / sprite.pixelsPerUnit;
    }

    // Update is called once per frame
    // LastUpdate ensures this code runs after camera has moved
    void LateUpdate()
    {
        // Move Background
        // track how much camera has moved
        Vector3 cameraMoved = cameraTransform.position - prevCameraPos;
        transform.position += new Vector3(cameraMoved.x * parallaxEffectMultiplier.x, cameraMoved.y * parallaxEffectMultiplier.y);
        // setting current position
        prevCameraPos = cameraTransform.position;

        // could add check for if we want infinite in either direction
        // Infinite Scroll
        // had to multiply by transform.localScale.x to stop BG snapping & implement smoothness
        if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= (textureUnitSizeX * transform.localScale.x)) {
            float offsetPosX = (cameraTransform.position.x - transform.position.x) % (textureUnitSizeX * transform.localScale.x);
            transform.position = new Vector3(cameraTransform.position.x + offsetPosX, transform.position.y);
        }
        if (Mathf.Abs(cameraTransform.position.y - transform.position.y) >= textureUnitSizeY) {
            float offsetPosY = (cameraTransform.position.y - transform.position.y) % textureUnitSizeY;
            transform.position = new Vector3(transform.position.x, cameraTransform.position.y + offsetPosY);
        }
    }
}
