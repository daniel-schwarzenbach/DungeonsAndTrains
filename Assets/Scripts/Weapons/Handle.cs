using HCIKonstanz.Colibri.Synchronization;
using NUnit.Framework;
using UniRx;
using UnityEngine;


public enum HandleState {
	Idle,
	Inside,
	Grabbed,
	TwoHanded
}

public class Handle : MonoBehaviour {
	public bool isUsedByOtherPlayer = false;

	public UnityEngine.Events.UnityEvent onRelease;
	public UnityEngine.Events.UnityEvent onGrab;

	public DamageDealer damageDealer;
	const float interactionDistance = 5.0f;
	const float interactionDistanceSqr = interactionDistance * interactionDistance;

	public float velocityMultiplier = 1.5f;
	public ControllerInput input;
	public HandleState state = HandleState.Idle;
	public GameObject parentObject;
	public Rigidbody parentRigidbody;
	public Transform parentTransform;
	public SyncTransform parentSyncTransform;
	private Collider cachedCollider;

	// hand = none, left, right
	public char hand = 'n';

	// velocity tracking
	Vector3 lastPosition;
	// velocity buffer
	Vector3[] velocityBuffer;
	int velocityBufferIndex = 0;
	public bool trackRotation = true;
	Quaternion lastRotation;
	Quaternion[] rotationBuffer;
	int rotationBufferIndex = 0;

	void Start() {
		InitHandle();
		if (input == null) {
			input = Global.controllerInput;
		}
		Sync.Receive("Use", UseListerner);
		Sync.Receive("StopUse", StopUseListerner);
	}

	/* bool initialized = false;
	void Initialize() {
		if (initialized) return;
		if (!Global.isHost) return;
		initialized = true;
		if (!state.Equals(HandleState.Idle) || isUsedByOtherPlayer) {
			return;
		}
		parentSyncTransform.PhysicsAuthority = false;
	} */

	public UnityEngine.Events.UnityEvent onUsedByOtherPlayer;

	void UseListerner(string id) {
		if (parentSyncTransform.Id != id) return;
		isUsedByOtherPlayer = true;
		onUsedByOtherPlayer.Invoke();
	}

	void StopUseListerner(string id) {
		if (parentSyncTransform.Id != id) return;
		isUsedByOtherPlayer = false;
	}

	public void InitHandle() {
		cachedCollider = GetComponent<Collider>();
		parentRigidbody = parentObject.GetComponent<Rigidbody>();
		parentSyncTransform = parentObject.GetComponent<SyncTransform>();
		parentTransform = parentObject.GetComponent<Transform>();
	}

	void FixedUpdate() {
		if (input == null) {
			input = Global.controllerInput;
		}
		if (input == null  || !input.enabled) {
			return;
		}
		if ((input.player.position - transform.position).sqrMagnitude > interactionDistanceSqr) {
			return;
		}
		switch (state) {
			case HandleState.Idle:
				UpdateIdle();
				break;
			case HandleState.Inside:
				UpdateInside();
				break;
			case HandleState.Grabbed:
				UpdateGrapped();
				break;
			case HandleState.TwoHanded:
				UpdateTwoHanded();
				break;
		}
	}

	void Update() {
		// only the knight can grab handles
		if (Global.playerType != PlayerType.Knight) {
			return;
		}
		if (input == null) {
			input = Global.controllerInput;
		}
		if (input == null  || !input.enabled) {
			return;
		}
		// update the position of the object
		if (state == HandleState.Grabbed) {
			Transform handTransform = hand == 'r' ? input.rightController : input.leftController;
        	Vector3 targetPos = handTransform.position;
			targetPos += offsetUp * parentObject.transform.up;
			
			Quaternion targetRot = handTransform.rotation * offsetRot;

			parentRigidbody.MovePosition(targetPos);
			parentRigidbody.MoveRotation(targetRot);
			parentTransform.position = targetPos;
			parentTransform.rotation = targetRot;
			// update the parent rigidbody's velocity to not move
			parentRigidbody.linearVelocity /= 2.0f;
			parentRigidbody.angularVelocity /= 2.0f;
			// update velocity
			UpdateVelocity(handTransform.position);
			if (trackRotation) {
				UpdateRotation(handTransform.rotation);
			}
    	} else if (state == HandleState.TwoHanded) {
			// update the position of the object so it is fix on the first hand but rotate according to both hands
			// Primary hand determines position
			Transform C1 = hand == 'r' ? input.rightController : input.leftController;
			Transform C2 = hand == 'r' ? input.leftController : input.rightController;

			Vector3 direction = vorzeichen * (C1.position - C2.position).normalized;
			
			// Position follows primary hand
			Vector3 targetPos = C1.position + direction * offsetUp;
			// rotate the the object so up is in direction of both hands while keeping the y rotation of the offset
			// first calculate the x
			Vector3 x = Vector3.Cross(direction, C1.forward).normalized;
			// then recalculate the new z=forward
			Vector3 z = Vector3.Cross(x, direction).normalized;
			Quaternion targetRot = Quaternion.LookRotation(z, direction);

			parentRigidbody.MovePosition(targetPos);
			parentRigidbody.MoveRotation(targetRot);
			parentTransform.position = targetPos;
			parentTransform.rotation = targetRot;
			
			// Dampen physics
			parentRigidbody.linearVelocity /= 2.0f;
			parentRigidbody.angularVelocity /= 2.0f;
			
			UpdateVelocity(C1.position);
			if (trackRotation) {
				UpdateRotation(C1.rotation);
			}
		}
	}

	void UpdateIdle() {
		bool leftIn = IsInColider(input.leftController);
		bool rightIn = IsInColider(input.rightController);
		if (rightIn && !(input.rightGrip || input.rightTrigger)) {
			state = HandleState.Inside;
		} else if (leftIn && !(input.leftGrip || input.leftTrigger)) {
			state = HandleState.Inside;
		}
	}

	void UpdateInside() {
		bool leftIn = IsInColider(input.leftController);
		bool rightIn = IsInColider(input.rightController);
		if (!leftIn && !rightIn) {
			state = HandleState.Idle;
			return;
		}
		if (rightIn && (input.rightGrip || input.rightTrigger)) {
			GripRight();
			return;
		} else if (leftIn && (input.leftGrip || input.leftTrigger)) {
			GripLeft();
			return;
		}
	}

	float vorzeichen = 1.0f;

	void TwoHanded() {
		state = HandleState.TwoHanded;
		// chek if the yOffset for the second hand is bigger, otherwise invert the vorzeichen
		Vector3 _2ndHandPos = hand == 'r' ? input.leftController.position : input.rightController.position;
		float offset = Vector3.Dot(parentObject.transform.position - _2ndHandPos, parentObject.transform.up);
		if (Mathf.Abs(offset) < Mathf.Abs(offsetUp)) {
			vorzeichen = -1.0f;
		} else {
			vorzeichen = 1.0f;
		}

		if (damageDealer != null) {
			damageDealer.isTwoHanded = true;
		}
	}

    bool secondHandWasInside = false;

	void UpdateGrapped() {
		bool rightHeld = input.rightGrip || input.rightTrigger;
		bool leftHeld = input.leftGrip || input.leftTrigger;
		if (hand == 'r') {
            bool leftIn = IsInColider(input.leftController);
            if (!leftIn) {
                secondHandWasInside = false;
            }
			if (!rightHeld) {
				Release();
			} else if (leftIn) {
                if (!leftHeld) {
                    secondHandWasInside = true;
                    return;
                } else if (secondHandWasInside) {
                    // switch to two handed
                    TwoHanded();
                    UpdateTwoHanded();
                    secondHandWasInside = false;
                    return;
                }
			}
		} else if (hand == 'l') {
            bool rightIn = IsInColider(input.rightController);
            if (!rightIn) {
                secondHandWasInside = false;
            }
			if (!leftHeld) {
				Release();
			} else if (rightIn) {
                if (!rightHeld) {
                    secondHandWasInside = true;
                    return;
                } else if (secondHandWasInside) {
                    // switch to two handed
                    TwoHanded();
                    UpdateTwoHanded();
                    return;
                }
			}
		}
		
	}

	void UpdateTwoHanded() {
		if (!(input.rightGrip || input.rightTrigger)) {
			OneHanded('l');
			UpdateGrapped();
			return;
		} else if (!(input.leftGrip || input.leftTrigger)) {
			OneHanded('r');
			UpdateGrapped();
			return;
		}
		
	}

	void Release() {
		hand = 'n';
		state = HandleState.Idle;
		parentRigidbody.useGravity = true;
		/* parentRigidbody.isKinematic = false;
		parentSyncTransform.isKinematic = false; */
		// apply velocity
		ApplyVelocity();
		if (trackRotation) {
			ApplyRotation();
		}
		onRelease.Invoke();
		if (damageDealer != null) {
			damageDealer.isTwoHanded = false;
		}
		Sync.Send("StopUse", parentSyncTransform.Id);
	}

	void OneHanded(char remainingHand) {
		hand = remainingHand;
		state = HandleState.Grabbed;
		GetOffset();
		if (damageDealer != null) {
			damageDealer.isTwoHanded = false;
		}
	}

	public float offsetUp;
	public Quaternion offsetRot;

	void GetOffset() {
		Transform controller = hand == 'r' ? input.rightController : input.leftController;
		offsetUp = Vector3.Dot(parentObject.transform.position - controller.position, parentObject.transform.up);
		offsetRot = Quaternion.Inverse(controller.rotation) * parentObject.transform.rotation;
	}

	public void GripRight() {
		Sync.Send("Use", parentSyncTransform.Id);
		
		hand = 'r';
		state = HandleState.Grabbed;
		parentRigidbody.useGravity = false;
		parentSyncTransform.PhysicsAuthority = true;
		/* parentRigidbody.isKinematic = true;
		parentSyncTransform.isKinematic = true; */
		parentRigidbody.isKinematic = false;
		parentSyncTransform.isKinematic = false;
		GetOffset();
		InitVelocityBuffer(input.rightController.position);
		if (trackRotation) {
			InitRotationBuffer(input.rightController.rotation);
		}
		onGrab.Invoke();
	}

	public void GripLeft() {
		Sync.Send("Use", parentSyncTransform.Id);
		hand = 'l';
		state = HandleState.Grabbed;
		parentRigidbody.useGravity = false;
		parentSyncTransform.PhysicsAuthority = true;
		/* parentRigidbody.isKinematic = true;
		parentSyncTransform.isKinematic = true; */
		parentRigidbody.isKinematic = false;
		parentSyncTransform.isKinematic = false;
		GetOffset();
		InitVelocityBuffer(input.leftController.position);
		if (trackRotation) {
			InitRotationBuffer(input.leftController.rotation);
		}
		onGrab.Invoke();
	}

	private bool IsInColider(Transform hand) {
		if (cachedCollider == null) return false;
		return cachedCollider.bounds.Contains(hand.position);
	}

	public void InitVelocityBuffer(Vector3 initialPosition) {
		velocityBuffer = new Vector3[5];
		lastPosition = initialPosition;
		velocityBufferIndex = 0;
		for (int i = 0; i < velocityBuffer.Length; i++) {
			velocityBuffer[i] = Vector3.zero;
		}
		Debug.Log("Initialized velocity buffer");
	}

	public void InitRotationBuffer(Quaternion initialRotation) {
		rotationBuffer = new Quaternion[5];
		lastRotation = initialRotation;
		rotationBufferIndex = 0;
		for (int i = 0; i < rotationBuffer.Length; i++) {
			rotationBuffer[i] = Quaternion.identity;
		}
		Debug.Log("Initialized rotation buffer");
	}

	void UpdateRotation(Quaternion currentRotation) {
		if (rotationBuffer == null) {
			InitRotationBuffer(currentRotation);
			return;
		}
		Quaternion deltaRotation = currentRotation * Quaternion.Inverse(lastRotation);
		rotationBuffer[rotationBufferIndex] = deltaRotation;
		rotationBufferIndex = (rotationBufferIndex + 1) % rotationBuffer.Length;
		lastRotation = currentRotation;
	}

	void UpdateVelocity(Vector3 currentPosition) {
		if (velocityBuffer == null) {
			InitVelocityBuffer(currentPosition);
			return;
		}
		Vector3 velocity = (currentPosition - lastPosition) / Time.deltaTime;
		velocityBuffer[velocityBufferIndex] = velocity;
		velocityBufferIndex = (velocityBufferIndex + 1) % velocityBuffer.Length;
		lastPosition = currentPosition;
	}

	void ApplyVelocity() {
		Vector3 averageVelocity = Vector3.zero;
		if (velocityBuffer == null) return;
		for (int i = 0; i < velocityBuffer.Length; i++) {
			averageVelocity += velocityBuffer[i];
		}
		averageVelocity /= velocityBuffer.Length;
		Debug.Log("Applying velocity: " + averageVelocity);
		parentRigidbody.linearVelocity = averageVelocity * velocityMultiplier;
	}

	void ApplyRotation() {
		Quaternion averageRotation = Quaternion.identity;
		if (rotationBuffer == null) return;
		for (int i = 0; i < rotationBuffer.Length; i++) {
			averageRotation *= rotationBuffer[i];
		}
		averageRotation = Quaternion.Slerp(Quaternion.identity, averageRotation, 1.0f / rotationBuffer.Length);
		// Convert quaternion to axis-angle for angular velocity
		averageRotation.ToAngleAxis(out float angle, out Vector3 axis);
		// Normalize angle to [-180, 180]
		if (angle > 180f) angle -= 360f;
		// Convert to angular velocity (radians per second)
		Vector3 angularVelocity = axis * (angle * Mathf.Deg2Rad) / (Time.deltaTime * 6f);
		
		Debug.Log("Applying rotation: " + angularVelocity);
		parentRigidbody.angularVelocity += angularVelocity;
	}



}
