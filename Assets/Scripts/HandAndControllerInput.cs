using UnityEngine;

public class HandAndControllerInput : MonoBehaviour {
	[Header("References")]
	public Transform rightController;
	public Transform leftController;
	public Transform rightIndexFinger;
	public Transform rightThumb;
	public Transform leftIndexFinger;
	public Transform leftThumb;

	public OVRHand rightHandOVR;
	public OVRHand leftHandOVR;


	[Header("Input States")]
	public bool rightPressed;
	public bool leftPressed;

	public Transform right;
	public Transform left;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
        Global.genericInput = this;
    }

	const float thumbPart = 0.875f;
	const float indexPart = 0.125f;

    // Update is called once per frame
    void Update() {
		if (leftHandOVR != null && leftHandOVR.IsTracked) {
			float leftPinchStrength = leftHandOVR.GetFingerPinchStrength(OVRHand.HandFinger.Index);
			leftPressed = leftPinchStrength > 0.85f;
			// 1/3 * leftIndexFinger + 2/3 * leftThumb for more stable input
            Vector3 leftPosition = leftIndexFinger.position * indexPart + leftThumb.position * thumbPart;
            Quaternion leftRotation = Quaternion.Slerp(leftIndexFinger.rotation, leftThumb.rotation, thumbPart);
            left.position = leftPosition;
			left.rotation = leftRotation;
		} else {
			float currentLeftTriggerState = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger);
			leftPressed = currentLeftTriggerState > Global.ε;
			left.position = leftController.position;
			left.rotation = leftController.rotation;
		}
		if (rightHandOVR != null && rightHandOVR.IsTracked) {
			float rightPinchStrength = rightHandOVR.GetFingerPinchStrength(OVRHand.HandFinger.Index);
			rightPressed = rightPinchStrength > 0.85f;
            Vector3 rightPosition = rightIndexFinger.position * indexPart + rightThumb.position * thumbPart;
            Quaternion rightRotation = Quaternion.Slerp(rightIndexFinger.rotation, rightThumb.rotation, thumbPart);
            right.position = rightPosition;
			right.rotation = rightRotation;
		} else {
			float currentRightTriggerState = OVRInput.Get(OVRInput.Axis1D.SecondaryIndexTrigger);
			rightPressed = currentRightTriggerState > Global.ε;
			right.position = rightController.position;
			right.rotation = rightController.rotation;
		}
        
    }
}
