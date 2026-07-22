using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class button : MonoBehaviour
{

	public void ClickSound ()
	{
		FindObjectOfType<audioManager> ().Play ("buttonClick");
	}
	public void HoverSound ()
	{
		FindObjectOfType<audioManager> ().Play ("buttonHover");
	}
}
