using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemySenses: MonoBehaviour
{

	public float viewRadius;
	[Range(0,360)]
	public float
		viewAngle;

	public LayerMask targetMask;
	public LayerMask obstacleMask;

	private enemyController ec;

	public PhysicsMaterial2D ignoredByDetect;

	public bool isActive = true;

	void Start ()
	{
		ec = GetComponent<enemyController> ();
	}

	void FixedUpdate ()
	{
		if (isActive) {
			findVisibleTargets ();
		}
	}

	void findVisibleTargets ()
	{
		Collider2D[] targetsInRadius = Physics2D.OverlapCircleAll (transform.position, viewRadius, targetMask);

		for (int i=0; i < targetsInRadius.Length; i++) {
			Transform target = targetsInRadius [i].transform;
			Vector3 dirToTarget = (target.position - transform.position).normalized;
			if (Vector3.Angle (transform.up, dirToTarget) < viewAngle / 2) {
				float dstToTarget = Vector2.Distance (transform.position, target.position);
				Debug.DrawRay (transform.position, dirToTarget, Color.red);
				if (!Physics2D.Raycast (transform.position, dirToTarget, dstToTarget, obstacleMask)) {
					ec.playerDetected = true;
				}
			}
		}
	}

	public viewCastInfo viewCast (float globalAngle)
	{
		Vector3 dir = dirFromAngle (globalAngle, true);
		RaycastHit hit;

		if (Physics.Raycast (transform.position, dir, out hit, viewRadius, obstacleMask)) {
			return new viewCastInfo (true, hit.point, hit.distance, globalAngle);
		} else
			return new viewCastInfo (false, transform.position + dir * viewRadius, viewRadius, globalAngle);
	}

	public Vector3 dirFromAngle (float angleDegrees, bool angleIsGlobal)
	{
		if (!angleIsGlobal) {
			angleDegrees += transform.eulerAngles.z;
		}
		//MIGHT BE WRONG YA DOINK
		return new Vector3 (Mathf.Cos (Mathf.PI / 2 + angleDegrees * Mathf.Deg2Rad), Mathf.Sin (Mathf.PI / 2 + angleDegrees * Mathf.Deg2Rad), 0);
	}

	public struct viewCastInfo
	{
		public bool hit;
		public Vector3 point;
		public float dst;
		public float angle;

		public viewCastInfo (bool _hit, Vector3 _point, float _dst, float _angle)
		{
			hit = _hit;
			point = _point;
			dst = _dst;
			angle = _angle;
		}
	}

	public bool detectPlayerInRadius (Transform playerPos, float radius, bool detectThroughTrigger)
	{
		Vector3 dirToTarget = (playerPos.position - transform.position).normalized;
		float dstToTarget = Vector2.Distance (transform.position, playerPos.position);
		
		bool rt = false;
		
		if (detectThroughTrigger) {
			Physics2D.queriesHitTriggers = false;
			RaycastHit2D hit = Physics2D.Raycast (transform.position, dirToTarget, dstToTarget);
			Physics2D.queriesHitTriggers = true;
			if (hit != null) {
				if (hit.collider.CompareTag ("Player") && dstToTarget <= radius)
					rt = true;
				else
					rt = false;
			}
		} else {
			RaycastHit2D hit = Physics2D.Raycast (transform.position, dirToTarget, dstToTarget);
			if (hit != null) { 
				if (hit.collider.CompareTag ("Player") && hit.collider.sharedMaterial != ignoredByDetect && dstToTarget <= radius)
					rt = true;
				else
					rt = false;
			}
		}
		
		return rt;
	}
}
