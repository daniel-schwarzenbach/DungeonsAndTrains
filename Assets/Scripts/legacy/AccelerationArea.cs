using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AccelerationArea : MonoBehaviour {
	[Header("Objects")]
	public List<Rigidbody> affectedRigidbodies;

	[Header("Read only")]
    // change in position
	public 	Vector3 dX;
	public 	Quaternion dQ;
	// change in velocity
	public 	Vector3 dV;
	public 	Quaternion ddQ;

	Vector3 lastPosition;
	Quaternion lastRotation;
	Vector3 lastVelocity;
	Vector3 lastAngularVelocity;


	Collider areaCollider;

	void Awake() {
		// Global.currentAA = this;
		lastPosition = transform.position;
		lastRotation = transform.rotation;
		lastVelocity = Vector3.zero;
		lastAngularVelocity = Vector3.zero;
		areaCollider = GetComponent<Collider>();
	}

	
    void FixedUpdate() {
		// Calculate changes in position
        dX = transform.position - lastPosition;
		// Calculate changes in rotation
		dQ = transform.rotation * Quaternion.Inverse(lastRotation);
		
		// Calculate velocity (change in position per second)
		Vector3 currentVelocity = dX / Time.fixedDeltaTime;
		// Calculate acceleration (change in velocity per second)
		dV = (currentVelocity - lastVelocity) / Time.fixedDeltaTime;
		
		// Calculate angular velocity from rotation change
		Vector3 angularAxis;
		float angularAngle;
		dQ.ToAngleAxis(out angularAngle, out angularAxis);
		if (angularAngle > 180f) angularAngle -= 360f; // normalize angle to [-180, 180]
		Vector3 currentAngularVelocity = angularAxis * (angularAngle * Mathf.Deg2Rad / Time.fixedDeltaTime);
		
		// Calculate angular acceleration
		Vector3 angularAcceleration = (currentAngularVelocity - lastAngularVelocity) / Time.fixedDeltaTime;
		ddQ = dQ; // store for debugging

		// Apply forces to all affected rigidbodies inside the area
		// Iterate backwards to safely remove items
		for (int i = affectedRigidbodies.Count - 1; i >= 0; i--) {
			Rigidbody rb = affectedRigidbodies[i];
			
			// Check if rb is not null
			if (rb == null) {
				affectedRigidbodies.RemoveAt(i);
				Debug.Log($"Removed null rb at index {i}");
				continue;
			}
			
			/* // Check if rb is still inside the area (use Collider not bounds for trigger colliders)
			Collider rbCollider = rb.GetComponent<Collider>();
			if (rbCollider != null && !areaCollider.bounds.Intersects(rbCollider.bounds)) {
				affectedRigidbodies.RemoveAt(i);
				Debug.Log($"Removed {rb.name} - outside bounds");
				continue;
			} */
			
			// Apply linear acceleration
			rb.AddForce(dV, ForceMode.Acceleration);
			
			// Apply tangential acceleration due to rotation
			// v_tangential = ω × r (where r is the vector from area center to object)
			Vector3 r = rb.position - transform.position;
			Vector3 tangentialAcceleration = Vector3.Cross(angularAcceleration, r);
			
			// Add centripetal acceleration: a_c = ω × (ω × r)
			Vector3 centripetalAcceleration = Vector3.Cross(currentAngularVelocity, Vector3.Cross(currentAngularVelocity, r));
			
			Vector3 totalRotationalAccel = tangentialAcceleration + centripetalAcceleration;
			rb.AddForce(totalRotationalAccel, ForceMode.Acceleration);
			
			// Apply angular acceleration
			rb.AddTorque(angularAcceleration, ForceMode.Acceleration);
			
			Debug.Log($"Applied force to {rb.name}: linear={dV}, rotational={totalRotationalAccel}");
		}

		// Update last values
		lastPosition = transform.position;
		lastRotation = transform.rotation;
		lastVelocity = currentVelocity;
		lastAngularVelocity = currentAngularVelocity;
    }

/* 	void OnTriggerEnter(Collider other) {
		if (other.attachedRigidbody != null && !affectedRigidbodies.Contains(other.attachedRigidbody) && other.attachedRigidbody.isKinematic == false) {
			affectedRigidbodies.Add(other.attachedRigidbody);
		}
	} */

	public bool IsInside(Vector3 position) {
		return areaCollider.bounds.Contains(position);
	}

	public void addToList(Rigidbody rb) {
		if (!affectedRigidbodies.Contains(rb)) {
			affectedRigidbodies.Add(rb);
		}
	}

	public void removeFromList(Rigidbody rb) {
		if (affectedRigidbodies.Contains(rb)) {
			affectedRigidbodies.Remove(rb);
		}
	}
}
