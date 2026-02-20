using UnityEngine;

public class ControllerInput : MonoBehaviour {
    

	[Header("Transforms")]

	public Transform player;
	public Transform leftController;
	public Transform rightController;

	[Header("Input States")]

	
    public Vector2 leftThumbstick;
	public Vector2 rightThumbstick;
	public bool rightTrigger;
	public bool leftTrigger;
	public bool rightGrip;
	public bool leftGrip;

	void Start() {
		Global.controllerInput = this;
	}

	// Update is called once per frame
	void Update() {
		leftThumbstick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
		rightThumbstick = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick);
		rightTrigger = OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger);
		leftTrigger = OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger);
		rightGrip = OVRInput.Get(OVRInput.Button.SecondaryHandTrigger);
		leftGrip = OVRInput.Get(OVRInput.Button.PrimaryHandTrigger);
	}
}
