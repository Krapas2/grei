using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet_controller : MonoBehaviour
{

	public float speedMax;
	public float speedMin;
	private Rigidbody2D rb;
	public float sprayVariation;
	private Vector2 startPoint;
	public PhysicsMaterial2D destroyBullet;

	// Use this for initialization
	void Start ()
	{
		startPoint = transform.position;

		rb = GetComponent<Rigidbody2D> ();

		float speed = Random.Range (speedMin, speedMax);

		float spray = Random.Range (-sprayVariation, sprayVariation);

		transform.Rotate (0, 0, spray, Space.Self);

		rb.velocity = transform.up * speed;
	}
	
	// Update is called once per frame
	void Update ()
	{
		if (Mathf.Abs (transform.position.x - startPoint.x) >= 30 || Mathf.Abs (transform.position.y - startPoint.y) >= 30) {
			Destroy (gameObject);
		}
	}

	void OnTriggerEnter2D (Collider2D col)
	{
		if (col.sharedMaterial == destroyBullet) 
			Destroy (gameObject);
	}
}