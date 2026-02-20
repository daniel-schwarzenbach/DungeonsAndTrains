using System;
using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SyncTransform))]
public class AffectedByVelocityField : MonoBehaviour {
	public Rigidbody rb;
	private RigidbodyInterpolation originalInterpolation;
	public SyncTransform syncTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
		if (rb == null) {
			rb = GetComponent<Rigidbody>();
			originalInterpolation = rb.interpolation;
		}
		if (syncTransform == null) {
			syncTransform = GetComponent<SyncTransform>();
		}
		if (!this.enabled) {
			return;
		}
		// only the one who has physics authority should set the parent to avoid conflicts
        // check if we are inside the velocity field at start
		if (Global.velocityField != null && Global.velocityField.enabled && Global.velocityField.IsInside(transform.position)) {
			SetVelocityField();
		} else {
			UnsetVelocityField();
		}
	}

	public void Reset() {
		if (Global.velocityField != null && Global.velocityField.enabled && Global.velocityField.IsInside(transform.position)) {
			SetVelocityField();
		} else {
			UnsetVelocityField();
		}
	} 

	public void SetVelocityField() {
		// only the one who has physics authority should set the parent to avoid conflicts
		if (syncTransform.PhysicsAuthority == false) {
			UnsetVelocityField();
			return;
		}
		transform.parent = Global.velocityField.transform;
		if (rb != null) {
			rb.interpolation = RigidbodyInterpolation.None;
		}
	}

	public void UnsetVelocityField() {
		transform.parent = null;
		if (rb != null) {
			rb.interpolation = originalInterpolation;
		}
	}

	void OnEnable() {
		if (Global.velocityField != null && Global.velocityField.enabled) {
			if (Global.velocityField.IsInside(transform.position)) {
				SetVelocityField();
			} else {
				UnsetVelocityField();
			}
		}
	}
}
