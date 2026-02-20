using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

// Affected by Acceleration Area
public class AffectedByAA : MonoBehaviour {
    AccelerationArea currentAA;
	Rigidbody rb;
	public bool isAffected = false;
	private SyncTransform syncTransform;
    void Start() {
		Debug.LogError("Deprecated: AffectedByAA is deprecated, please use AffectedByVelocityField instead.");
        //currentAA = Global.currentAA;
		if (currentAA == null) {
			Debug.LogWarning("No AccelerationArea found for AffectedByAA on " + gameObject.name);
			return;
		}
		rb = GetComponent<Rigidbody>();
		if (rb == null) {
			Debug.LogWarning("No Rigidbody found on AffectedByAA on " + gameObject.name);
			return;
		}
		if (currentAA.IsInside(transform.position)) {
			currentAA.affectedRigidbodies.Add(rb);
			isAffected = true;
			// add the current velocity to the rb
			rb.linearVelocity += currentAA.dX;
		}
		syncTransform = GetComponent<SyncTransform>();
	}

    // For efficient physics calculations, use FixedUpdate
    void FixedUpdate() {
        if (currentAA.isActiveAndEnabled)  {
			// Only the physics authority should modify rigidbodies
			if (syncTransform != null && syncTransform.PhysicsAuthority == false) {
				return;
			}
			// Check if inside the acceleration area
			if (currentAA.IsInside(transform.position)) {
				if (!isAffected) {
					currentAA.affectedRigidbodies.Add(rb);
					isAffected = true;
				}
			} else if (isAffected) {
				currentAA.affectedRigidbodies.Remove(rb);
				isAffected = false;
			}
		}
    }
}
