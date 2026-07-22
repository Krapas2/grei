using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor (typeof(enemyController))]
public class enemyDetectEditor : Editor
{

	void OnSceneGUI ()
	{
		enemyController ec = (enemyController)target;
		Handles.color = Color.white;
		Handles.DrawWireArc (ec.transform.position, Vector3.back, Vector3.up, 360, ec.listenShotRadius);
		Handles.DrawWireArc (ec.transform.position, Vector3.back, Vector3.up, 360, ec.listenWalkRadius);
	}

}
