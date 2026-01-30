using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateEnemy : MonoBehaviour
{
	public GameObject enemy;
	public int xPos;
	public int yPos;
    public int zPos;
	public int enemyCount;
    public int TotalenemyCount;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(EnemyDrop());
    }

    IEnumerator EnemyDrop(){

        while (enemyCount < 7)
    	{
    		xPos = Random.Range(290, 440);
    		yPos = Random.Range(1, 5);
            zPos = Random.Range(50, 185);

    		Instantiate(enemy, new Vector3(xPos, yPos, zPos), Quaternion.identity);
    		yield return new WaitForSeconds(1.2f);
    		enemyCount +=1;
            TotalenemyCount +=1;

    	}
    }
}
