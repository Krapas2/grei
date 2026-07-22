using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyDrops : MonoBehaviour
{
	private enemyController ec;
	public GameObject[] drops;

	// Use this for initialization
	void Start ()
	{
		ec = GetComponent<enemyController> ();
	}
	
	// Update is called once per frame
	void Update ()
	{
		if (ec.currentHP <= 0f) {
			Instantiate (drops [Random.Range (0, drops.Length)], transform.position, transform.rotation);
		}
	}
}
