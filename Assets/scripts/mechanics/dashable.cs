using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dashable : MonoBehaviour
{

	public player_controller playerCon;
	private GameObject player;
	public float damage;

	public float delay;
	private float timer = 0f;

	public bool canGoThrough;

	public BoxCollider2D collide;

	// Use this for initialization
	void Start ()
	{
		player = playerCon.gameObject;
	}
	
	// Update is called once per frame
	void FixedUpdate ()
	{
		if (playerCon.dashing && !canGoThrough) {
			collide.isTrigger = true;
		}
	}

	void OnTriggerStay2D (Collider2D col)
	{

		
		if (col.gameObject == player && !playerCon.dashing) {
			if (canGoThrough) {
				timer -= Time.deltaTime;

				if (timer <= 0) {
					playerCon.currentHP -= damage;
					timer = delay;
				}
			} else {
				collide.isTrigger = false;
			}
		}
	}

	void OnTriggerExit2D (Collider2D col)
	{
		if (col.gameObject == player) {
			timer = 0;
		}
	}

}
