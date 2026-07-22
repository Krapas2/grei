using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lockLevels : MonoBehaviour
{

	public GameObject[] blocks;

	// Use this for initialization
	void Start ()
	{
		for (int i = 0; i < 3; i++) {
			blocks [i].SetActive (!(PlayerPrefs.GetInt ("level", 2) >= i + 3));
		}
	}
}
