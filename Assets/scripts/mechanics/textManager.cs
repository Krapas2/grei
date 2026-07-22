using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class textManager : MonoBehaviour
{

	public Text sceneText;
	public string desiredText;
	public bool displayText = true;

	// Use this for initialization
	void Start ()
	{
		
	}
	
	// Update is called once per frame
	void Update ()
	{
		
	}

	void OnTriggerEnter2D (Collider2D col)
	{
		if (col.gameObject.layer == 9 && displayText) {
			sceneText.text = desiredText;
			sceneText.gameObject.SetActive (true);
		}
	}
	void OnTriggerExit2D (Collider2D col)
	{
		
		if (col.gameObject.layer == 9 && displayText)
			sceneText.gameObject.SetActive (false);
	}

}
