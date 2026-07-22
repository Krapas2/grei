using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cameracontroller : MonoBehaviour
{

	public GameObject player;
	public float maxOffset = 10f;

	private Vector3 offset;
	private Vector3 origOffset;



	// Use this for initialization
	void Start ()
	{
		
		offset = transform.position - player.transform.position;
		origOffset = offset;

	}

	// Update is called once per frame
	void LateUpdate ()
	{
		
		Vector3 mousePos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		
		if (Input.GetKey (KeyCode.Space)) {
			offset = mousePos - player.transform.position;
			if (offset.magnitude > maxOffset) {
				offset = offset.normalized * maxOffset;
			}
		} else
			offset = origOffset;
		
		offset.z = -10;
		transform.position = player.transform.position + offset;

		//reset
		
		if (Input.GetKey (KeyCode.R)) {
			Time.timeScale = 1f;
			SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
		}
		
		//-----
	}
}
