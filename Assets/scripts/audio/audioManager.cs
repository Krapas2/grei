using UnityEngine.Audio;
using System;
using UnityEngine;

public class audioManager : MonoBehaviour
{

	public sound[] sounds;

	public static audioManager instance;

	// Use this for initialization
	void Awake ()
	{

		if (instance == null)
			instance = this;
		else {
			Destroy (gameObject);
			return;
		}

		DontDestroyOnLoad (gameObject);

		foreach (sound s in sounds) {
			s.source = gameObject.AddComponent<AudioSource> ();
			s.source.clip = s.clip;

			s.source.volume = s.volume;
			s.source.pitch = s.pitch;
			s.source.loop = s.loop;
		}
	}
	
	public void Play (string name)
	{
		sound s = Array.Find (sounds, sound => sound.name == name);
		if (s == null)
			return;
		s.source.Play ();
	}

	public void Stop (string name)
	{
		sound s = Array.Find (sounds, sound => sound.name == name);
		if (s == null)
			return;
		s.source.Stop ();
	}

	public AudioSource GetSource (string name)
	{
		sound s = Array.Find (sounds, sound => sound.name == name);
		if (s == null)
			return null;
		return s.source;
	}
}
