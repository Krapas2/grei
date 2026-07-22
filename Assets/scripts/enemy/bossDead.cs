using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class bossDead : MonoBehaviour
{

	public enemyController boss;
	private Image img;

	void Start ()
	{
		img = GetComponent<Image> ();
	}
	
	// Update is called once per frame
	void Update ()
	{

		if (boss.currentHP <= 0) {
			Time.timeScale = 0f;
			if (img.color.a < 1) {
				Color tempColor = img.color;
				tempColor.a += .1f;
				img.color = tempColor;
			} else
				SceneManager.LoadScene ("Credits");
		}

	}
}
