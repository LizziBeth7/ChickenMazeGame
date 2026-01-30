using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerTarget : MonoBehaviour
{
	public float health = 500f;
	public float hurt = 1f;
	void OnControllerColliderHit (ControllerColliderHit hit)
	{
		if(hit.gameObject.tag == "Enemy")
		{
			Debug.Log("Hit_Enemy");
			health -= hurt;
		}
		if (health <= 0f)
		{
			Die();
		}
		
	}
		void Die ()
		{

    		Debug.Log("Respawn");
    		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}

}
