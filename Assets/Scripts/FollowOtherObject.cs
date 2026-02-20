using UnityEngine;

public class FollowOtherObject : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform target;

	public bool autocalculateOffset = false;
	public Vector3 offsetPosition = Vector3.zero;
	public Quaternion offsetRotation = Quaternion.identity;
	public bool hasOffstet = false;

	void Start() {
		if (autocalculateOffset && target != null) {
			offsetPosition = Quaternion.Inverse(target.rotation) * (transform.position - target.position);
			offsetRotation = Quaternion.Inverse(target.rotation) * transform.rotation;
			hasOffstet = true;
		}
		if (offsetPosition == Vector3.zero && offsetRotation == Quaternion.identity) {
			hasOffstet = false;
		}
	}

    // Update is called once per frame
    void Update() {
        if (target == null) return;
		if (!hasOffstet) {
			transform.SetPositionAndRotation(target.position, target.rotation);
			return;
		}
		transform.SetPositionAndRotation(target.position + target.rotation * offsetPosition, target.rotation * offsetRotation);
	}
}
