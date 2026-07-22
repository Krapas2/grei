using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor (typeof(enemySenses))]
public class fovEditor : Editor
{

	void OnSceneGUI ()
	{
		enemySenses fov = (enemySenses)target;
		Handles.color = Color.white;
		Handles.DrawWireArc (fov.transform.position, Vector3.back, Vector3.up, 360, fov.viewRadius);
		Vector3 angleA = fov.dirFromAngle (-fov.viewAngle / 2, false);
		Vector3 angleB = fov.dirFromAngle (fov.viewAngle / 2, false);

		Handles.DrawLine (fov.transform.position, fov.transform.position + angleA * fov.viewRadius);
		Handles.DrawLine (fov.transform.position, fov.transform.position + angleB * fov.viewRadius);
	}

}
