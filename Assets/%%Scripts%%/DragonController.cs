using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonController : MonoBehaviour
{
   public float LookRadius = 20f;

   public float MoveSpeed = 20f;
   public float gravity = -9.8f;
   public CharacterController controller;
   Vector3 velocity;

   Transform target;
   Transform spawnArea;

   void Start() {

   		target = PlayerManager.instance.player.transform;
   		spawnArea = DragonManager.instance.spawnArea.transform;

   	}

   void Update()
   {
   		if(Vector2.Distance(transform.position,target.position) <= LookRadius){
   		transform.LookAt(target);
        
    }else{
        transform.LookAt(spawnArea);

    }
		Vector3 move = transform.right + transform.forward ;
        controller.Move(move * MoveSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);	

   }

   void OnDrawGizmosSelected(){

    	Gizmos.color = Color.red;
    	Gizmos.DrawWireSphere(transform.position, LookRadius);
    }
}
