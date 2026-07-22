using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class levelSelect : MonoBehaviour
{

	public void selectLevel (int buildIndex)
	{
		Debug.Log (buildIndex);
		Debug.Log (PlayerPrefs.GetInt ("level", 2));


		Time.timeScale = 1f;
		if (buildIndex <= PlayerPrefs.GetInt ("level", 2))
			SceneManager.LoadScene (buildIndex);
	}
}
