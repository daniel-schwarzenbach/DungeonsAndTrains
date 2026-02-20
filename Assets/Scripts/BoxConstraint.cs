using Unity.XR.CoreUtils;
using UnityEngine;

// Box Constraint forces a Rigidbody to stay within a defined box area
public class BoxConstraint : MonoBehaviour {
    Rigidbody chachedRigidbody;
	public Collider Box;
	public float forceMultiplier = 100f;

	void Start() {
		chachedRigidbody = GetComponent<Rigidbody>();
		if (chachedRigidbody == null) {
			Debug.LogWarning("No Rigidbody found on BoxConstraint on " + gameObject.name);
			return;
		}
		if (Box == null) {
			Debug.LogWarning("No Box Collider assigned to BoxConstraint on " + gameObject.name);
			return;
		}
	}

	void FixedUpdate() {
		if (Box == null || chachedRigidbody == null) return;

		Vector3 closestPoint = Box.ClosestPoint(chachedRigidbody.position);
		if (closestPoint != chachedRigidbody.position) {
			// The Rigidbody is outside the box, apply a force to push it back in
			Vector3 boxCenter = Box.bounds.center;
			Vector3 direction = boxCenter - chachedRigidbody.position;
			chachedRigidbody.AddForce(direction * forceMultiplier, ForceMode.Acceleration);
			if (direction.sqrMagnitude > 10.0f) {
				// if the object is very far outside the box, teleport it back to the closest point
				chachedRigidbody.MovePosition(boxCenter);
				Global.gameManager.TeleportToSpawnPoint();
			}

		}
	}
}
