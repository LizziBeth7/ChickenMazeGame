using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillageTrapTarget : MonoBehaviour
{
    void onCollisionEnter (Collision collisionInfo)
    {
    	if (collisionInfo.collider.tag == "Player")
   	  	{
    		GetComponent<PlayerTarget>().hurt = 250;
    	}
    }
}
