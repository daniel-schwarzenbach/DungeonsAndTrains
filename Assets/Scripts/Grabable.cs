using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SyncTransform))]
public class Grabable : MonoBehaviour {

	bool isUsedByOtherPlayer = false;
	public float velocitymultiplier = 1.0f;
	const float interactionDistance = 5.0f;
	const float interactionDistanceSqr = interactionDistance * interactionDistance;
	public HandAndControllerInput input;
	public HandleState state = HandleState.Idle;
	public UnityEvent onRelease;
	public UnityEvent onGrab;
	private Rigidbody cachedRigidbody;
	private SyncTransform cachedSyncTransform;
	private Collider cachedCollider;

	// hand = none, left, right
	public char hand = 'n';

	void Awake() {
		cachedCollider = GetComponent<Collider>();
		cachedRigidbody = GetComponent<Rigidbody>();
		cachedSyncTransform = GetComponent<SyncTransform>();
	}

	void Start() {
		if (input == null) {
			input = Global.genericInput;
		}
		Sync.Receive("Use", UseListerner);
		Sync.Receive("StopUse", StopUseListerner);
	}

	bool initialized = false;
	void Initialize() {
		if (initialized) return;
		if (!Global.isHost) return;
		initialized = true;
		cachedSyncTransform.PhysicsAuthority = false;
	}

	public void SetUse() {
		Sync.Send("Use", cachedSyncTransform.Id);
	}

	public void StopUse() {
		Sync.Send("StopUse", cachedSyncTransform.Id);
	}

	void UseListerner(string id) {
		if (cachedSyncTransform.Id != id) return;
		isUsedByOtherPlayer = true;
	}

	void StopUseListerner(string id) {
		if (cachedSyncTransform.Id != id) return;
		isUsedByOtherPlayer = false;
	}

	void Update() {
		if (isUsedByOtherPlayer) return;
		// only update if you are within interaction distance
		if (Global.gameManager == null) return;
		if ((Global.gameManager.Player.position - transform.position).sqrMagnitude > interactionDistanceSqr) {
			return;
		}
		if (input == null) {
			input = Global.genericInput;
		}
		if (input == null  || !input.enabled) {
			return;
		}
		Initialize();
		// update the position of the object
		if (state == HandleState.Grabbed) {
			Transform controller = hand == 'r' ? input.right : input.left;
			if (controller == null) return;
			Vector3 targetPos = controller.position + controller.rotation * offsetPosition;
			cachedRigidbody.MovePosition(targetPos);
			
			Quaternion targetRot = controller.rotation * offsetRotation;
			cachedRigidbody.MoveRotation(targetRot);
			/* transform.position = targetPos;
			transform.rotation = targetRot; */
			// dampen physics while holding the object
			cachedRigidbody.linearVelocity /= 2.0f;
			cachedRigidbody.angularVelocity /= 2.0f;
			// transform.SetPositionAndRotation(target.position + target.rotation * offsetPosition, target.rotation * offsetRotation);
		}
	}

	void FixedUpdate() {
		if (input == null) {
			input = Global.genericInput;
		}
		if (input == null  || !input.enabled) {
			return;
		}
		if ((Global.gameManager.Player.position - transform.position).sqrMagnitude > interactionDistanceSqr) {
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
		}
	}

	void UpdateIdle() {
		bool leftIn = IsInColider(input.left);
		bool rightIn = IsInColider(input.right);
		if (rightIn && !(input.rightPressed)) {
			state = HandleState.Inside;
		} else if (leftIn && !(input.leftPressed)) {
			state = HandleState.Inside;
		}
	}

	void UpdateInside() {
		bool leftIn = IsInColider(input.left);
		bool rightIn = IsInColider(input.right);
		if (!leftIn && !rightIn) {
			state = HandleState.Idle;
			return;
		}
		if (rightIn && (input.rightPressed)) {
			GripRight();
			return;
		} else if (leftIn && (input.leftPressed)) {
			GripLeft();
			return;
		}
	}

	void UpdateGrapped() {
		if (hand == 'r') {
			if (!input.rightPressed) {
				Release();
			}
		} else if (hand == 'l') {
			if (!input.leftPressed) {
				Release();
			}
		}
		
	}

	void Release() {
		hand = 'n';
		state = HandleState.Idle;
		cachedRigidbody.useGravity = true;
		/* cachedRigidbody.isKinematic = false;
		cachedSyncTransform.isKinematic = false; */
		if (velocitymultiplier != 1.0f) {
			cachedRigidbody.linearVelocity *= velocitymultiplier;
		}
		onRelease.Invoke();
		Sync.Send("StopUse", cachedSyncTransform.Id);
	}

	private Vector3 offsetPosition;
	private Quaternion offsetRotation;

	void GetOffset() {
		Transform controller = hand == 'r' ? input.right : input.left;
		offsetPosition = Quaternion.Inverse(controller.rotation) * (transform.position - controller.position);
		offsetRotation = Quaternion.Inverse(controller.rotation) * transform.rotation;
	}

	void GripRight() {
		Sync.Send("Use", cachedSyncTransform.Id);
		hand = 'r';
		state = HandleState.Grabbed;
		cachedRigidbody.useGravity = false;
		cachedSyncTransform.PhysicsAuthority = true;
		GetOffset();
		onGrab.Invoke();
		cachedRigidbody.isKinematic = false;
		cachedSyncTransform.isKinematic = false;
	}

	void GripLeft() {
		Sync.Send("Use", cachedSyncTransform.Id);
		hand = 'l';
		state = HandleState.Grabbed;
		cachedRigidbody.useGravity = false;
		cachedSyncTransform.PhysicsAuthority = true;
		GetOffset();
		onGrab.Invoke();
		cachedRigidbody.isKinematic = false;
		cachedSyncTransform.isKinematic = false;
	}

	private bool IsInColider(Transform hand) {
		if (hand == null) return false;
		if (cachedCollider == null) return false;
		return cachedCollider.bounds.Contains(hand.position);
	}



}
