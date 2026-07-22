using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[SelectionBase]
public class player_controller : MonoBehaviour
{
	public float maxHP;
	[HideInInspector]
	public float
		currentHP;
	public Image hpBar;

	[HideInInspector]
	public bool
		isSneaking;
	public float sneakMoveSpeed;
	public float moveSpeed;
	private float currentMoveSpeed;
	private Vector2 moveVelocity;
	public float dashSpeed;
	public float dashStop;
	[HideInInspector]
	public bool
		dashing;

	public GameObject inaccuratebullet;
	public GameObject baseBullet;
	public Transform firePoint;
	public float rof;
	public int shells;
	private float startTime;
	public int weapon;
	public GameObject[] gameWeapon = new GameObject[3];
	public GameObject[] iconWeapon = new GameObject[3];
	public float[] maxAmmo = new float[3];
	public float[] currentAmmo = new float[3];
	public Image ammoBar;

	public Text gameover;
	public Text sceneText;

	private float lastHP;

	//public cameracontroller cameraCon;

	private Rigidbody2D rb;

	// Use this for initialization
	void Start ()
	{
		currentMoveSpeed = moveSpeed;
		rb = GetComponent<Rigidbody2D> ();
		startTime = Time.time;
		currentHP = maxHP;
		lastHP = currentHP;
	}

	void LateUpdate ()
	{
		if (lastHP > currentHP && currentHP > 0) {
			FindObjectOfType<audioManager> ().Play ("playerHurt");
		}
		lastHP = currentHP;
	}

	// Update is called once per frame
	void FixedUpdate ()
	{

		
		//sneaking
		if (Input.GetKey (KeyCode.LeftControl) || Input.GetKey (KeyCode.Q)) {
			currentMoveSpeed = sneakMoveSpeed;
			isSneaking = true;
		} else
			currentMoveSpeed = moveSpeed;
		//--------

		Vector3 mousePos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		mousePos.z = 0;

		//movimento

		Vector2 moveInput = new Vector2 (Input.GetAxisRaw ("Horizontal"), Input.GetAxisRaw ("Vertical"));
		moveVelocity = moveInput.normalized * currentMoveSpeed;
		//rb.MovePosition (rb.position + moveVelocity * Time.fixedDeltaTime);
		if (moveInput != Vector2.zero && !dashing)
			rb.velocity = moveVelocity;
		else if (!dashing)
			rb.velocity = Vector2.zero;

		if (Input.GetButtonDown ("Fire2") && !dashing) {


			Vector3 dashDirection;
			/*
			Vector3 dashDirection = dashDirection = new Vector3 (
				mousePos.x - transform.position.x,
				mousePos.y - transform.position.y,
				transform.position.z
				);*/

			if (rb.velocity == Vector2.zero) {
				dashDirection = new Vector3 (
					mousePos.x - transform.position.x,
					mousePos.y - transform.position.y,
					transform.position.z
				);
			} else {
				dashDirection = new Vector3 (
					rb.velocity.x,
					rb.velocity.y,
					transform.position.z
				);
			}
				
			dashDirection = (dashDirection).normalized * dashSpeed;
				
			rb.velocity += new Vector2 (dashDirection.x, dashDirection.y);

			dashing = true;
		} else if (dashing && Mathf.Abs (rb.velocity.magnitude) <= dashStop) {
			rb.velocity = Vector2.zero;
			dashing = false;
		}

		Vector2 lookDirection = new Vector2 (
			mousePos.x - transform.position.x,
			mousePos.y - transform.position.y
		);

		transform.up = lookDirection;

		//---------

		//combate

		if (Input.GetKeyDown (KeyCode.Alpha1)) {
			weapon = 0;
		}
		if (Input.GetKeyDown (KeyCode.Alpha2)) {
			weapon = 1;
		}
		if (Input.GetKeyDown (KeyCode.Alpha3)) {
			weapon = 2;
		}

		if (Input.mouseScrollDelta.y != 0) {
			weapon += (int)(Input.mouseScrollDelta.y);

			weapon = mod (weapon, 3);

			if (weapon < 0)
				weapon = -(weapon) + 3;
		}

		if (weapon == 0) {
			rof = 0.50f;
			activateWeapon (gameWeapon, iconWeapon, 0);
		} else if (weapon == 1) {
			rof = 0.75f;
			activateWeapon (gameWeapon, iconWeapon, 1);
		} else if (weapon == 2) {
			rof = 0.1f;
			activateWeapon (gameWeapon, iconWeapon, 2);
		}

		float t = Time.time - startTime;

		if (t >= rof && Input.GetButton ("Fire1")) {
			Shoot ();
		}


		ammoBar.fillAmount = currentAmmo [weapon] / maxAmmo [weapon];

		//-------

		hpBar.fillAmount = currentHP / maxHP;

		//gameover

		if (currentHP <= 0) {
			FindObjectOfType<audioManager> ().Play ("playerDeath");
			sceneText.gameObject.SetActive (false);
			gameover.gameObject.SetActive (true);
			gameObject.SetActive (false);
		}

		//--------
	}

	void OnTriggerEnter2D (Collider2D col)
	{
		if (col.gameObject.layer == 12) {
			Destroy (col.gameObject);
			currentHP--;
		}
	}

	void Shoot ()
	{

		startTime = Time.time;

		currentAmmo [weapon] = Mathf.Clamp (currentAmmo [weapon], 0, maxAmmo [weapon]);

		if (weapon == 0) {
			Instantiate (baseBullet, firePoint.position, firePoint.rotation);
			FindObjectOfType<audioManager> ().Play ("shot");
		}

		if (weapon == 1 && currentAmmo [1] > 0f) {
			int i = 1;
			Instantiate (baseBullet, firePoint.position, firePoint.rotation);
			currentAmmo [weapon]--;
			while (i<=shells-1) {
				Instantiate (inaccuratebullet, firePoint.position, firePoint.rotation);
				currentAmmo [weapon]--;
				i++;
			}
			i = 0;
			FindObjectOfType<audioManager> ().Play ("shot");
		} else if (weapon == 1) {
			FindObjectOfType<audioManager> ().Play ("click");
		}

		if (weapon == 2 && currentAmmo [2] > 0f) {
			Instantiate (inaccuratebullet, firePoint.position, firePoint.rotation);
			currentAmmo [weapon]--;
			FindObjectOfType<audioManager> ().Play ("shot");
		} else if (weapon == 2) {
			FindObjectOfType<audioManager> ().Play ("click");
		}

		enemyController[] enemies = GameObject.FindObjectsOfType (typeof(enemyController)) as enemyController[];

		for (int i = 0; i < enemies.Length; i++) {
			if (enemies [i].hasSenses) {
				if (enemies [i].es.isActive && enemies [i].es.detectPlayerInRadius (transform, enemies [i].listenShotRadius, true))
					enemies [i].playerDetected = true;
			}
		}
	}

	void activateWeapon (GameObject[] weapons, GameObject[] icons, int desired)
	{
		for (int i = 0; i<weapons.Length; i++) {
			if (i == desired) {
				weapons [i].SetActive (true);
				icons [i].SetActive (true);
			} else {
				weapons [i].SetActive (false);
				icons [i].SetActive (false);
			}
		}
	}

	int mod (int x, int m)
	{
		int r = x % m;
		return r < 0 ? r + m : r;
	}
}
