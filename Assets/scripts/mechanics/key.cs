using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class key : MonoBehaviour
{

	public openScene[] doorsLocked;
	private player_controller playerCon;

	void Start ()
	{
		playerCon = FindObjectOfType<player_controller> ();
		Debug.Log (playerCon.name);
		
	}
	
	void OnTriggerEnter2D (Collider2D col)
	{
		Debug.Log ("hey");
		if (col.gameObject == playerCon.gameObject) {
			for (int i = 0; i < doorsLocked.Length; i++) {
				doorsLocked [i].canOpen = true;
				doorsLocked [i].gameObject.GetComponent<textManager> ().displayText = false;
			}
			Destroy (this.gameObject);
		}
	}
}
