using UnityEngine;

[RequireComponent(typeof(Collider))]
public class VelocityField : MonoBehaviour {

	private Collider cachedCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Global.velocityField = this;
		cachedCollider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other) {
		AffectedByVelocityField affected = other.GetComponent<AffectedByVelocityField>();
		if (affected != null && affected.enabled && other.transform.parent == null) {
			affected.SetVelocityField();
		}
	}

	void OnTriggerExit(Collider other) {
		AffectedByVelocityField affected = other.GetComponent<AffectedByVelocityField>();
		if (affected != null && other.transform.parent == this.transform) {
			affected.UnsetVelocityField();
		}
	}

	public bool IsInside(Vector3 position) {
		return cachedCollider.bounds.Contains(position);
	}

	/* // deparent all children when disabled
	void OnDisable() {
		StartCoroutine(DeparentChildren());
	}

	private System.Collections.IEnumerator DeparentChildren() {
		yield return null; // Wait one frame
		foreach (Transform child in transform) {
			AffectedByVelocityField affected = child.GetComponent<AffectedByVelocityField>();
			if (affected != null) {
				child.parent = null;
			}
		}
	} */
}
