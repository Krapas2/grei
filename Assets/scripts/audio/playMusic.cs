using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playMusic : MonoBehaviour
{

	public string music;

	// Use this for initialization
	void Start ()
	{
		
		if (!FindObjectOfType<audioManager> ().GetSource (music).isPlaying) {
			AudioSource[] AS = FindObjectsOfType<AudioSource> ();

			for (int i = 0; i < AS.Length; i++) {
				AS [i].Stop ();
			}

			FindObjectOfType<audioManager> ().Play (music);
		}
	}
}
