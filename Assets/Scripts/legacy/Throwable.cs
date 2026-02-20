using HCIKonstanz.Colibri.Synchronization;
using NUnit.Framework;
using UnityEngine;



public class Throwable : MonoBehaviour {

	// -------- PUBLIC MEMBERS --------

	[Header("Materials")]
	// standard material
	public Material standardMaterial;
	// yellow material for highlighting
	public Material highlightMaterial;
	// red material for selection
	public Material selectedMaterial;
	// Start is called once before the first execution of Update after the MonoBehaviour is created

	[Header("Game Manager")]
	// game manager to tell about selection
	public GameManager gm;

	[Header("Settings")]

	public float throwFactor = 2f;

	// -------- PRIVATE MEMBERS --------

	

	private SelectionState currentState = SelectionState.None;
	private char hand = 'n'; // 'l' for left, 'r' for right, 'n' for none

	// Cached components
	private Renderer cachedRenderer;
	private Collider cachedCollider;
	private Rigidbody cachedRigidbody;
	private SyncTransform syncTransform;

	// Callculate Velocity
	private Vector3 previousPosition;
	private const int velocitySamples = 5;
	private Vector3[] velocityBuffer;
	private int velocityBufferIndex = 0;
	void Start() {
		cachedRenderer = GetComponent<Renderer>();
		cachedCollider = GetComponent<Collider>();
		cachedRigidbody = GetComponent<Rigidbody>();
		velocityBuffer = new Vector3[velocitySamples];
		syncTransform = GetComponent<SyncTransform>();
		
	}

	// Update is called once per frame
	void Update() {
		// only the thower can interact with the throwable objects
		if (gm == null || (syncTransform != null && gm.isBaller == false)) return;
		// save computation if object is too far away
		if ((transform.position - gm.Player.position).sqrMagnitude > Global.interactionDistance) {
			return;
		}
		UpdateSelection();
		if (currentState == SelectionState.Selected) {
			
		}
	}

	// update function for controller
	void UpdateSelection() {

		bool pointingRight;
		bool pointingLeft;
		bool pressingRight;
		bool pressingLeft;
		if (gm.leftHandIsTracked) {
			pointingLeft = IsInColider(gm.leftIndexFinger);
			pressingLeft = gm.leftFingerPinching;
		} else {
			pointingLeft = IsInColider(gm.leftController);
			pressingLeft = gm.leftTriggerPressing;
		}
		if (gm.rightHandIsTracked) {
			pointingRight = IsInColider(gm.rightIndexFinger);
			pressingRight = gm.rightFingerPinching;
		} else {
			pointingRight = IsInColider(gm.rightController);
			pressingRight = gm.rightTriggerPressing;
		}
		bool pointingEither = pointingLeft || pointingRight;


		switch (currentState) {
			case SelectionState.None:
				if (pointingEither) {
					Highlight();
				}
				break;

			case SelectionState.Highlighted:
				if (pointingEither) {
					if (pointingRight && pressingRight) {
						Select('r');
					} else if (pointingLeft && pressingLeft) {
						Select('l');
					}
				}
				else {
					Neutralize();
				}
				break;

			case SelectionState.Selected:
				FollowOffset();
				TrackVelocity();
				if (!pressingLeft && hand == 'l' ||
				 		!pressingRight && hand == 'r') {
					if (pointingEither) {
						Highlight();
					}
					else {
						Neutralize();
					}
				}
				break;
		}
	}

	
	
	private bool IsInColider(Transform hand) {
		// check if the hand is inside the collider bounds
		if (hand == null) return false;
		if (cachedCollider == null) return false;
		return cachedCollider.bounds.Contains(hand.position);
	}

	private void Neutralize() {
		// if currently selected, deselect first
		if (currentState == SelectionState.Selected) {
			Deselect();
		}
		currentState = SelectionState.None;
		SetMaterial(standardMaterial);
	}

	private void Highlight() {
		// if currently selected, deselect first
		if (currentState == SelectionState.Selected) {
			Deselect();
		}
		currentState = SelectionState.Highlighted;
		SetMaterial(highlightMaterial);
	}

	private Vector3 offsetPos;
	private Quaternion offsetRot;

	private void get_offset(Transform parent) {
		offsetPos = parent.InverseTransformPoint(transform.position);
		offsetRot = Quaternion.Inverse(parent.rotation) * transform.rotation;
	}

	private void FollowOffset() {
		Transform parent = GetCurrentController();
		if (parent == null) return;

		transform.position = parent.TransformPoint(offsetPos);
		transform.rotation = parent.rotation * offsetRot;
	}

	private void Select(char selectedhand) {
		hand = selectedhand;
		currentState = SelectionState.Selected;
		SetMaterial(selectedMaterial);
		// get the offset of the object to the controller
		get_offset(GetCurrentController());
		// disable gravity while holding
		if (cachedRigidbody != null) {
			cachedRigidbody.useGravity = false;
			cachedRigidbody.isKinematic = true;
			// Clear velocity buffer
			ClearVelocityBuffer();
		}
		// sync transform
		if (syncTransform != null) {
			syncTransform.UseLocalTransform = true;
			syncTransform.PhysicsAuthority = true;
			syncTransform.isKinematic = true;	
		}
	}

	private void Deselect() {
		hand = 'n';
		if (cachedRigidbody != null) {
			cachedRigidbody.useGravity = true;
			cachedRigidbody.isKinematic = false;
			// Apply throwing velocity
			Vector3 throwVelocity = CalculateAverageVelocity();
			cachedRigidbody.linearVelocity = throwVelocity;
			// sync transform
			if (syncTransform != null) {
				syncTransform.isKinematic = false;
			}
		}
	}

	private void SetMaterial(Material material) {
		if (cachedRenderer != null && material != null) {
			cachedRenderer.material = material;
		}
	}

	private void TrackVelocity() {
		Transform controller = GetCurrentController();
		if (controller == null) return;

		Vector3 currentPosition = controller.position;
		Vector3 velocity = (currentPosition - previousPosition) / Time.deltaTime;

		// Store in circular buffer
		velocityBuffer[velocityBufferIndex] = velocity;
		velocityBufferIndex = (velocityBufferIndex + 1) % velocitySamples;

		previousPosition = currentPosition;
	}

	private Transform GetCurrentController() {
		// hands
		if (gm.leftHandIsTracked && hand == 'l') {
			return gm.leftIndexFinger;
		}
		else if (gm.rightHandIsTracked && hand == 'r') {
			return gm.rightIndexFinger;
			
		}
		// controllers
		else if (hand == 'l') {
			return gm.leftController;
		}
		else {
			return gm.rightController;
		}
	}

	private void ClearVelocityBuffer() {
		for (int i = 0; i < velocitySamples; i++) {
			velocityBuffer[i] = Vector3.zero;
		}
		velocityBufferIndex = 0;
	}
	
	private Vector3 CalculateAverageVelocity() {
		Vector3 sum = Vector3.zero;
		for (int i = 0; i < velocitySamples; i++) {
			sum += velocityBuffer[i];
		}
		return throwFactor * sum / velocitySamples;
	}
}
