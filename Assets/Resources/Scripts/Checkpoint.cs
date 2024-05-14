using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    Transform checkpointPos;
    SpriteRenderer spriteRenderer;
    [SerializeField] Sprite activeCheckpoint;
    GameObject[] checkpoints;
    AudioSource audioSource;
    [SerializeField] public AudioClip checkpointActive;

    // Start is called before the first frame update
    void Start()
    {
        checkpointPos = GetComponent<Transform>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        checkpoints = GameObject.FindGameObjectsWithTag("Respawn");
        audioSource = GetComponent<AudioSource>();
        audioSource.Stop();
        /*
        Debug.Log("Reading checkpoints data");
        foreach (GameObject checkpoint in checkpoints) {
            Debug.Log(checkpoint.name);
        }
        */
    }

    /*
    // Update is called once per frame
    void Update()
    {
        
    }
    */

    void OnTriggerExit2D(Collider2D other)
    {
        Player_Movement player = other.GetComponent<Player_Movement>();
        if (player != null) {
            audioSource.PlayOneShot(checkpointActive, 1.0f);
            //Debug.Log("player");
            foreach (GameObject checkpoint in checkpoints) {
                if (checkpointPos.position == checkpoint.transform.position) {
                    spriteRenderer.sprite = activeCheckpoint;
                    player.SetSpawnPoint(checkpoint);
                }
            }
        }
    }
}
