using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cutscene_End_Transition : MonoBehaviour
{
    [SerializeField] float cutsceneTimer = 60f;
    [SerializeField] string sceneName = "Tutorial";

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(NextScene());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator NextScene() {
        yield return new WaitForSeconds(cutsceneTimer);
        SceneManager.LoadScene(sceneName);
    }
}
