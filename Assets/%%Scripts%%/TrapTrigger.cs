using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
	private Collider t_Collider;

    // Start is called before the first frame update
    void Start()
    {
        t_Collider = GetComponent<Collider>();

    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.Find("ImportantBucket").GetComponent<GenerateEnemy>().enemyCount == 0 && t_Collider.enabled == false && GameObject.Find("ImportantBucket").GetComponent<GenerateEnemy>().TotalenemyCount == 7)
        {
        	Debug.Log("Floor Activated");
            t_Collider.enabled = true;
        }

    }
}
