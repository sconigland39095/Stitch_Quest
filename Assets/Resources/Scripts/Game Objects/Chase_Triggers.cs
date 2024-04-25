using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ZoneType {
        NONE,
        START,
        END
}

public class Chase_Triggers : MonoBehaviour
{
    public ZoneType zoneType;
    public EnemyChase enemyChase;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (zoneType == ZoneType.START) {
            Player_Movement player = other.GetComponent<Player_Movement>();
            if (player != null) {
                enemyChase.startChasing = true;
            }
        }
        else if (zoneType == ZoneType.END) {
            if (enemyChase == other.GetComponent<EnemyChase>()) {
                enemyChase.startChasing = false;
                enemyChase.die();
            }
        }
    }
}
