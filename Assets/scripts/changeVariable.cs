using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class changeVariable : MonoBehaviour
{

	private player_controller playerCon;
	private GameObject player;
	public int variable;
	public float addAmount;
	
	// Use this for initialization
	void Start ()
	{
		playerCon = FindObjectOfType<player_controller> ();
		player = playerCon.gameObject;
	}
	
	void OnTriggerEnter2D (Collider2D col)
	{
		
		if (col.gameObject == player) {
			


			if (variable == 0 && playerCon.currentHP < playerCon.maxHP) {
				playerCon.currentHP += addAmount;
				Destroy (gameObject);
			} else if (variable != 0 && playerCon.currentAmmo [variable - 1] < playerCon.maxAmmo [variable - 1]) {
				playerCon.currentAmmo [variable - 1] += addAmount;
				Destroy (gameObject);
			}
		}
	}
}
