using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class openScene : MonoBehaviour
{

	public player_controller player;
	public AstarPath ap;

	public Transform openBar;
	private Vector2 transformSize;
	public float openSpeed;
	public bool horizontal;
	private Vector3 edge;
	public bool canOpen = true;

	// Use this for initialization
	void Start ()
	{
		if (horizontal)
			edge = Vector3.right;
		else
			edge = Vector3.up;

	}
	
	// Update is called once per frame
	void Update ()
	{
		
	}

	void OnTriggerStay2D (Collider2D col)
	{
		if (col.gameObject.layer == player.gameObject.layer && Input.GetKey (KeyCode.E) && canOpen) {
			openBar.localScale -= new Vector3 (edge.x, edge.y, 0) * openSpeed;
			if (horizontal && Mathf.Abs (openBar.localScale.x) <= openSpeed) {
				Destroy (gameObject);
				ap.Scan (ap.graphs);
			} else if (Mathf.Abs (openBar.localScale.y) <= openSpeed) {
				Destroy (gameObject);
				ap.Scan (ap.graphs);
			}
		}
	}
}
