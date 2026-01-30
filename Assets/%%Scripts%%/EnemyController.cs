using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
   public float LookRadius = 20f;

   public float MoveSpeed = 20f;
   public float gravity = -9.8f;
   public CharacterController controller;
   Vector3 velocity;

   public Animator anim;

   Transform target;
   Transform spawnPoint;

   void Start() {

   		target = PlayerManager.instance.player.transform;
   		spawnPoint = EnemyManager.instance.spawnPoint.transform;

   	}

   void Update()
   {
   		if(Vector2.Distance(transform.position,target.position) <= LookRadius)
      {
   		   transform.LookAt(target);
         anim.SetInteger("State", 1);
         Vector3 move = transform.right + transform.forward;
         controller.Move(move * MoveSpeed * Time.deltaTime);
        
    }else{
        transform.LookAt(spawnPoint);
        anim.SetInteger("State", 0);
    }

     if(Vector2.Distance(transform.position, target.position) <= 5)
        {
          anim.SetBool("Attack", true);
        }
        else{
          anim.SetBool("Attack", false);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

   }

   void OnDrawGizmosSelected(){

    	Gizmos.color = Color.red;
    	Gizmos.DrawWireSphere(transform.position, LookRadius);
    }

}