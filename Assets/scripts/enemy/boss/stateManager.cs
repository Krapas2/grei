using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class stateManager : MonoBehaviour
{

	public Transform[] spawnPoints;
	private GameObject[] minions;
	public GameObject enemy;

	private enemyController ec;
	private enemySenses es;

	private bool started = false;

	private float fightHP;

	public float DamageChangeState;

	// Use this for initialization
	void Start ()
	{
		
		ec = GetComponent<enemyController> ();
		es = GetComponent<enemySenses> ();
		minions = new GameObject[spawnPoints.Length];
	}
	
	// Update is called once per frame
	void Update ()
	{

		if (started) {
			if (ec.currentHP <= fightHP - DamageChangeState) { // PLAYER DAMAGES BOSS
				Debug.Log ("state 2");
				stateChange (2); // boss spawns minions and rests
				fightHP = ec.currentHP;
			}
			if (!objectsEnabled (minions)) { // PLAYER KILLS ALL MINIONS
				Debug.Log ("state 1");
				stateChange (1); // boss fights player
			}
		} else if (ec.playerDetected == true) { // PLAYER IS FIRST DETECTED
			started = true;
			fightHP = ec.currentHP;
		}

	}

	private void stateChange (int state)
	{

		if (state == 1) {
			ec.playerDetected = true;
			es.isActive = true;

		} else if (state == 2) {
			ec.playerDetected = false;
			es.isActive = false;
			Spawn ();
		}

	}

	private void Spawn ()
	{
		for (int i = 0; i < spawnPoints.Length; i++) {
			minions [i] = Instantiate (enemy, spawnPoints [i].position, Quaternion.identity);
		}
	}

	private bool objectsEnabled (GameObject[] objects)
	{
		bool rt = false;
		for (int i = 0; i<objects.Length; i++) {
			Debug.Log (objects [i]);
			if (objects [i] != null) {
				rt = true;
			}
		}
		return rt;
	}


}
