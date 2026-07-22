using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

[SelectionBase]
public class scene : MonoBehaviour
{

	public player_controller player;

	public bool destructable;
	public float health;

	public bool drops;
	public GameObject drop;

	public AstarPath ap;

	// Use this for initialization
	void Start ()
	{

	}
	
	// Update is called once per frame
	void FixedUpdate ()
	{
		if (health <= 0) {
			Destroy (gameObject);
			ap.Scan (ap.graphs);
			if (drops)
				Instantiate (drop, transform.position, transform.rotation);
		}
	}

	void OnTriggerEnter2D (Collider2D col)
	{
		if ((col.gameObject.layer == player.inaccuratebullet.layer || col.gameObject.layer == player.inaccuratebullet.layer) && destructable)
			health--;
	}


}
