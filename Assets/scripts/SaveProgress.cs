using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveProgress : MonoBehaviour
{

	// Use this for initialization
	void Start ()
	{
		if (SceneManager.GetActiveScene ().buildIndex > PlayerPrefs.GetInt ("level", 2)) {
			PlayerPrefs.SetInt ("level", SceneManager.GetActiveScene ().buildIndex);
			Debug.Log (PlayerPrefs.GetInt ("level", 2));
		}
	}

}
