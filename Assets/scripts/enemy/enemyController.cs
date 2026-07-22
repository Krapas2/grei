using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using UnityEditor;

[SelectionBase]
public class enemyController : MonoBehaviour
{

	public float maxHP;
	//[HideInInspector]
	public float
		currentHP;

	public int weapon;
	private float rof;
	private float startROFTime;
	public int shells;
	public Transform firePoint;
	public GameObject baseBullet;
	public GameObject inaccurateBullet;
	
	//public float chaseSpeed;
	public float patrolSpeed;
	public float chaseSpeed;

	public player_controller player;
	public bool patrols;

	public bool
		playerDetected;

	public float playerDistance;

	public Transform[] moveSpots;
	private int nextSpot = 0;
	public float waitTime;
	private float currentWaitTime;

	public audioManager audio;
	private AIDestinationSetter ds;
	private AIPath ap;

	public LayerMask obstacleMask;
	public LayerMask playerMask;
	public float listenShotRadius;
	public float listenWalkRadius;
	[HideInInspector]
	public bool
		hasSenses;
	[HideInInspector]
	public enemySenses
		es;

	public bool isBoss = false;

	private bool playNotice = false;

	// Use this for initialization
	void Start ()
	{
		Physics2D.queriesStartInColliders = false;

		ds = GetComponent<AIDestinationSetter> ();
		ap = GetComponent<AIPath> ();

		hasSenses = GetComponent<enemySenses> () != null;
		if (hasSenses)
			es = GetComponent<enemySenses> ();


		ap.canMove = false;

		currentWaitTime = waitTime;

		currentHP = maxHP;
	}

	void LateUpdate ()
	{
		if (playNotice != playerDetected) {
			FindObjectOfType<audioManager> ().Play ("enemyNotice");
		}
		playNotice = playerDetected;
	}

	// Update is called once per frame
	void FixedUpdate ()
	{
		if (es.detectPlayerInRadius (player.transform, listenWalkRadius, true) && (player.dashing || !player.isSneaking) && es.isActive) {
			playerDetected = true;
		}

		if (currentHP <= 0) {
			FindObjectOfType<audioManager> ().Play ("enemyDeath");
			Destroy (gameObject);
		}

		if (weapon == 0)
			rof = 0.50f;
		else if (weapon == 1)
			rof = 0.75f;
		else if (weapon == 2)
			rof = 0.1f;
		



		if (playerDetected) {
			ap.canMove = true;
			aproachPlayer ();
			float t = Time.time - startROFTime;
			
			if (t >= rof && es.detectPlayerInRadius (player.transform, listenShotRadius, false)) {
				Shoot ();
			}
		} else {
			if (patrols) {
				patrol ();
				ap.canMove = true;
			}
		}
	}

	void OnTriggerEnter2D (Collider2D col)
	{
		if (col.gameObject.layer == 10 && es.isActive) {
			Destroy (col.gameObject);
			currentHP--;
			if (currentHP > 0)
				FindObjectOfType<audioManager> ().Play ("enemyHurt");
			playerDetected = true;
		}
	}


	void patrol ()
	{
		
		ap.maxSpeed = patrolSpeed;
		ap.endReachedDistance = .5f;
		ds.target = moveSpots [nextSpot];
		//transform.position = Vector2.MoveTowards (transform.position, moveSpots [nextSpot].position, patrolSpeed * Time.deltaTime);

		//if (Vector2.Distance (transform.position, moveSpots [nextSpot].position) < ap.endReachedDistance) {

		//transform.position = moveSpots[nextSpot].position;

		if (currentWaitTime <= 0) {
			nextSpot++;
			if (nextSpot >= moveSpots.Length)
				nextSpot = 0;
			
			//ap.maxSpeed = patrolSpeed;
			//ds.target = moveSpots[nextSpot];

			currentWaitTime = waitTime;
		} else
			currentWaitTime -= Time.deltaTime;
		//}

	}
	void aproachPlayer ()
	{
		ap.endReachedDistance = playerDistance;
		ap.maxSpeed = chaseSpeed;
		ds.target = player.transform;


	}
	void Shoot ()
	{

		Vector2 direction = new Vector2 (
			player.transform.position.x - transform.position.x,
			player.transform.position.y - transform.position.y
		);
		transform.up = direction;

		startROFTime = Time.time;
		
		if (weapon == 0)
			Instantiate (baseBullet, firePoint.position, firePoint.rotation);
		
		
		if (weapon == 1) {
			int i = 0;
			while (i<shells) {
				Instantiate (inaccurateBullet, firePoint.position, firePoint.rotation);
				i++;
			}
			i = 0;
		}
		
		if (weapon == 2)
			Instantiate (inaccurateBullet, firePoint.position, firePoint.rotation);

		enemyController[] enemies = GameObject.FindObjectsOfType (typeof(enemyController)) as enemyController[];
		
		for (int i = 0; i < enemies.Length; i++) {
			if (enemies [i].es.detectPlayerInRadius (player.transform, enemies [i].listenShotRadius, true) && enemies [i].es.isActive) {
				enemies [i].playerDetected = true;
			}
		}
		FindObjectOfType<audioManager> ().Play ("shot");
	}
}
