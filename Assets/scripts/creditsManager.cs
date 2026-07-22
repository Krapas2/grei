using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class creditsManager : MonoBehaviour
{

	public float timeOnScreen;
	public creditsManager[] nextCredit;

	private bool opaque;

	private Text txt;

	// Use this for initialization
	void Start ()
	{
		Time.timeScale = 1f;
		txt = GetComponent<Text> ();
	}
	
	// Update is called once per frame
	void Update ()
	{

		if (txt.color.a < 1f && !opaque) {
			Color tempColor = txt.color;
			tempColor.a += .1f;
			txt.color = tempColor;
		} else if (!opaque) {
			opaque = true;
		} else {
			timeOnScreen -= Time.deltaTime;
			if (timeOnScreen <= 0f) {
				if (txt.color.a > 0f) {
					Color tempColor = txt.color;
					tempColor.a -= .1f;
					txt.color = tempColor;
				} else {
					if (nextCredit.Length != 0) {
						for (int i = 0; i < nextCredit.Length; i++) {
							nextCredit [i].gameObject.SetActive (true);
						}
						gameObject.SetActive (false);
					} else
						SceneManager.LoadScene (0);
				}
			}
		}


	}
}
