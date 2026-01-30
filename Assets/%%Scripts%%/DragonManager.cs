using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonManager : MonoBehaviour
{
	public static DragonManager instance;

	void Awake()
	{
		instance = this;
	}
	public GameObject spawnArea;
}
