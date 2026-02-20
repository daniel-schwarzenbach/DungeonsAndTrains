using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

public enum SpellState {
	Normal,
	CreatingWood,
	CreatingFire,
	FireBallAccelerate,
	Idle
};

public class SpellRecognizer : MonoBehaviour {
	

	[Header("Player")]
	public Transform playerHead;
	public GameObject PlayerRig;

	public GameObject teleportEffectPrefab;

	[Header("Freezer")]
	public GameObject freezer;
	public Emitter freezerEmitter;

	[Header("Wood")]
	public GameObject woodPrefab;
	public float woodDistance = 0.7f;
	public GameObject woodEffect;

	[Header("Fire")]

	public GameObject fireEffectPrefab;
	GameObject fireEffectInstance;
	public GameObject fireBallPrefab;

	[Header("Hands")]

	public bool rightGrip;
	public bool leftGrip;

	[Header("Hand Left")]
	public Transform leftIndexTip;
	public Transform leftIndexBase;
	public Transform leftMiddleTip;
	public Transform leftMiddleBase;
	public Transform leftRingTip;
	public Transform leftRingBase;
	public Transform leftPinkyTip;
	public Transform leftPinkyBase;
	public Transform leftThumbTip;
	public Transform leftThumbBase;
	public Transform leftWrist;

	[Header("Hand Right")]
	public Transform rightIndexTip;
	public Transform rightIndexBase;
	public Transform rightMiddleTip;
	public Transform rightMiddleBase;
	public Transform rightRingTip;
	public Transform rightRingBase;
	public Transform rightPinkyTip;
	public Transform rightPinkyBase;
	public Transform rightThumbTip;
	public Transform rightThumbBase;
	public Transform rightWrist;

	[Header("Read Only")]
	public SpellState state = SpellState.Normal;

	public bool teleportGesture = false;
	public bool isLeftPinching = false;
	public bool isRightPinching = false;
	public bool isLeftFlat = false;
	public bool isRightFlat = false;

	public bool all_fingers_close = true;

	[Header("Debug")]
	public bool dIndex = false;
	public bool dThumb = false;
	public bool dMiddle = false;
	public bool dRing = false;
	public bool dPinky = false;
	// PRIVATE
	private LineRenderer teleportCircleRenderer;

	public float teleportGestureTime = 0.0f;
	private const float teleportGestureStartTime = 0.5f;
	private Vector3 teleportPoint = Vector3.zero;
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        teleportCircleRenderer = CreateLineRenderer("TeleportCircle");
    }

	private LineRenderer CreateLineRenderer(string name) {
		GameObject rayObject = new GameObject(name);
		rayObject.transform.SetParent(transform);
		
		LineRenderer lr = rayObject.AddComponent<LineRenderer>();
		lr.startWidth = 0.01f;
		lr.endWidth = 0.01f;
		lr.material = new Material(Shader.Find("Sprites/Default"));
		lr.material.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
		lr.startColor = Color.blue;
		lr.endColor = Color.blue;
		lr.enabled = false;
		
		return lr;
	}

	private void TeleportTo(Vector3 vec) {
		Vector3 pos = vec + (PlayerRig.transform.position - playerHead.transform.position);
		pos.y = vec.y;
		PlayerRig.transform.position = pos;
		if (teleportEffectPrefab != null) {
			Instantiate(teleportEffectPrefab, pos, Quaternion.identity);
		}
	}

	bool CheckTeleportGesture(bool instaReturn) {
		teleportGesture = false;
		if (instaReturn) return false;
		teleportGesture = (leftIndexTip.position - rightThumbTip.position).sqrMagnitude < Global.σsqrt &&
		(leftThumbTip.position - rightIndexTip.position).sqrMagnitude < Global.σsqrt;
		if (!teleportGesture) return false;
		// get the the crossproduct of the two hand directions to determine the teleport direction
		
		Vector3 start = (rightIndexTip.position + leftIndexTip.position) / 2f;
		Vector3 direction = (start - playerHead.position).normalized;
	    Vector3 next_teleportPoint = CheckFloorLook(start, direction);
		if (next_teleportPoint != Vector3.zero) {
			teleportPoint = next_teleportPoint;
			teleportGestureTime = teleportGestureStartTime;
			return true;
		}
		return false;
	}

	// check if the ray from the head first hits some collider with the tag Floor, and if it does draw a circle at the hit point and return the point
	Vector3 CheckFloorLook(Vector3 start, Vector3 direction) {
        RaycastHit hit;
        if (Physics.Raycast(start, direction, out hit)) {
            if (hit.collider.CompareTag("Floor")) {
                // Draw a debug circle at the hit point
                teleportCircleRenderer.enabled = true;
				float radius = 0.3f;
				int segments = 32;
				teleportCircleRenderer.positionCount = segments;
				teleportCircleRenderer.loop = true; // Ensure the LineRenderer is set to Loop in inspector or here
				
				Vector3[] points = new Vector3[segments];
				for (int i = 0; i < segments; i++) {
					float angle = i * 2 * Mathf.PI / segments;
					points[i] = hit.point + new Vector3(Mathf.Cos(angle) * radius, 0.02f, Mathf.Sin(angle) * radius);
				}
				teleportCircleRenderer.SetPositions(points);
                
                return hit.point;
            }
        }
        return Vector3.zero;
    }

	private const float λ = 0.9f;

	Vector3? flatLeftHand() {
		dIndex = Vector3.Dot(leftIndexBase.forward, leftIndexTip.forward) > 0.7f;
		if (Vector3.Dot(leftIndexBase.forward, leftIndexTip.forward) < 0.7f) return null;
		Vector3 fingersDir = (leftIndexTip.position - leftIndexBase.position).normalized;
		Vector3 thumbDir = (leftThumbTip.position - leftThumbBase.position).normalized;
		// debug
		dThumb = Vector3.Dot(fingersDir, thumbDir) < 0.65f;
		dMiddle = Vector3.Dot(fingersDir, leftMiddleTip.forward) > λ;
		dRing = Vector3.Dot(fingersDir, leftRingTip.forward) > λ;
		dPinky = Vector3.Dot(fingersDir, leftPinkyTip.forward) > λ;

		if (	Vector3.Dot(fingersDir, leftMiddleTip.forward) > λ &&
				Vector3.Dot(fingersDir, leftRingTip.forward) > λ &&
				Vector3.Dot(fingersDir, leftPinkyTip.forward) > λ/*  &&
				Vector3.Dot(fingersDir, thumbDir) < 0.65f */) {
			return -Vector3.Cross(fingersDir, leftThumbTip.position - leftThumbBase.position).normalized;
		}
		return null;
	}

	Vector3? flatRightHand() {
		if (Vector3.Dot(rightIndexBase.forward, rightIndexTip.forward) < 0.7f) return null;
		Vector3 fingersDir = (rightIndexTip.position - rightIndexBase.position).normalized;
		Vector3 thumbDir = (rightThumbTip.position - rightThumbBase.position).normalized;
		if (	Vector3.Dot(fingersDir, rightMiddleTip.forward) > λ &&
				Vector3.Dot(fingersDir, rightRingTip.forward) > λ &&
				Vector3.Dot(fingersDir, rightPinkyTip.forward) > λ/* &&
				Vector3.Dot(fingersDir, thumbDir) < 0.65f */) {
			return Vector3.Cross(fingersDir, thumbDir).normalized;
		}
		return null;
	}

	public bool FreezeGesture;

	float idleTime = 0.0f;
	const float idleDuration = 2.0f;

    // Update is called once per frame
    void Update() {
		leftGrip = false;
		rightGrip = false;
		switch (state) {
			case SpellState.Normal:
				NormalUpdate();
				break;
			case SpellState.CreatingWood:
				CreateWoodUpdate();
				break;
			case SpellState.CreatingFire:
				CreateFireUpdate();
				break;
			case SpellState.FireBallAccelerate:
				UpdateFireBallAccelerate();
				break;
			case SpellState.Idle:
				idleTime += Time.deltaTime;
				if (idleTime >= idleDuration) {
					state = SpellState.Normal;
					idleTime = 0.0f;
				}
				break;
		}
	}

	void NormalUpdate() {
		isLeftPinching = (leftIndexTip.position - leftThumbTip.position).sqrMagnitude < Global.δsqrt;
		isRightPinching = (rightIndexTip.position - rightThumbTip.position).sqrMagnitude < Global.δsqrt;
	    all_fingers_close = allFingersClose(); 
		CheckTeleportGesture(isRightPinching || isLeftPinching || all_fingers_close);
		if (teleportGestureTime > 0.0f) {
			teleportGestureTime -= Time.deltaTime;
			if (isLeftPinching && isRightPinching) {
				teleportGestureTime = 0.0f;
				TeleportTo(teleportPoint);
			}
			if (teleportGestureTime <= 0.0f) {
				teleportCircleRenderer.enabled = false;
				
			} else {
				return;
			}
		} else {
			/* teleportRayRenderer.enabled = false; */
		}
		freezerEmitter.emitting = false;
		Vector3? leftFlatNormal = flatLeftHand();
		Vector3? rightFlatNormal = flatRightHand();
		isLeftFlat = leftFlatNormal.HasValue;
		isRightFlat = rightFlatNormal.HasValue;
		// freeze gesture
		FreezeGesture = isLeftFlat && 
			isRightFlat && 
			!all_fingers_close && 
			Vector3.Dot(leftThumbTip.forward, leftIndexTip.forward) < 0.5f && 
			Vector3.Dot(rightThumbTip.forward, rightIndexTip.forward) < 0.5f &&
			Vector3.Dot(leftFlatNormal.Value, rightFlatNormal.Value) > 0.5f && 
			Vector3.Dot(leftIndexTip.forward, rightIndexTip.forward) > 0.5f;
		if (FreezeGesture) {
			freezerEmitter.emitting = true;
			Vector3 avgNormal = (leftFlatNormal.Value + rightFlatNormal.Value).normalized;
			Vector3 fingersDir = (leftIndexTip.forward + rightIndexTip.forward).normalized;
			freezer.transform.forward = avgNormal;
			freezer.transform.position = (leftWrist.position + rightWrist.position) / 2f + avgNormal * 0.2f + fingersDir * 0.2f;
			freezer.transform.forward = avgNormal;
			return;
		} else {
			freezerEmitter.emitting = false;
		}
		// wood gesture
		if (isLeftFlat && isRightFlat && all_fingers_close) {
			state = SpellState.CreatingWood;
			woodDeltaTime = woodDeltaTimeStart;
			woodEffect.SetActive(true);
			return;
		}
		// fire gesture
		if (all_fingers_close &&!isLeftFlat && !isRightFlat && !isLeftPinching && !isRightPinching) {
			state = SpellState.CreatingFire;
			fireDeltaTime = fireDeltaTimeStart;
			fireTime = fireDuration;
			fireEffectInstance = Instantiate(fireEffectPrefab, (leftThumbTip.position + rightRingTip.position) / 2f, Quaternion.identity);
			fireEffectInstance.GetComponent<SyncTransform>().PhysicsAuthority = true;
			return;
		}
		// check gripping
		/* CheckGrippingLeft();
		CheckGrippingRight(); */
    }

	void CheckGrippingLeft() {
		bool allignFingers = Vector3.Dot(leftIndexTip.forward, leftRingTip.forward) > λ &&
		Vector3.Dot(leftIndexTip.forward, leftMiddleTip.forward) > λ &&
		Vector3.Dot(leftIndexTip.forward, leftPinkyTip.forward) > λ;
		bool antiallignRoot = Vector3.Dot(leftIndexBase.forward, leftRingTip.forward) > -0.5;
		leftGrip = allignFingers && antiallignRoot;
	}

	void CheckGrippingRight() {
		bool allignFingers = Vector3.Dot(rightIndexTip.forward, rightRingTip.forward) > λ &&
		Vector3.Dot(rightIndexTip.forward, rightMiddleTip.forward) > λ &&
		Vector3.Dot(rightIndexTip.forward, rightPinkyTip.forward) > λ;
		bool antiallignRoot = Vector3.Dot(rightIndexBase.forward, rightRingTip.forward) > -0.5;
		rightGrip = allignFingers && antiallignRoot;
	}

	private float woodDeltaTime = 0.0f;
	private const float woodDeltaTimeStart = 0.1f;

	void CreateWoodUpdate() {
		if (woodDeltaTime <= 0.0f) {
			state = SpellState.Normal;
			woodEffect.SetActive(false);
			return;
		}
		
		woodDeltaTime -= Time.deltaTime;
		Vector3 position = (leftIndexTip.position + rightThumbTip.position) / 2f;
		woodEffect.transform.position = position;
		Vector3? leftFlatNormal = flatLeftHand();
		Vector3? rightFlatNormal = flatRightHand();
		isLeftFlat = leftFlatNormal.HasValue;
		isRightFlat = rightFlatNormal.HasValue;
		if (isLeftFlat && isRightFlat && 
		Vector3.Dot(leftFlatNormal.Value, rightFlatNormal.Value) < -0.5f) {
			woodDeltaTime = woodDeltaTimeStart;
			if ((leftIndexTip.position - rightThumbTip.position).sqrMagnitude 
			> (woodDistance * woodDistance)) {
				// create wood between the hands
				Quaternion rotation = Quaternion.LookRotation((rightThumbTip.position - leftIndexTip.position).normalized, (leftFlatNormal.Value - rightFlatNormal.Value).normalized);
				GameObject wood = Instantiate(woodPrefab, position, rotation);
				// set the sync transform physics authority
				wood.GetComponent<SyncTransform>().PhysicsAuthority = true;
				state = SpellState.Idle;
				idleTime = 0f;
				woodEffect.SetActive(false);
			}
			
		}
	}

	float fireTime = 0.0f;
	float fireDuration = 1.0f;
	private float fireDeltaTime = 0.0f;
	private const float fireDeltaTimeStart = 0.15f;

	void SetFireEffectPostion() {
		Vector3 position = (leftThumbTip.position + rightRingTip.position) / 2f;
		fireEffectInstance.transform.position = position;
	}
	void CreateFireUpdate() {
		if (fireDeltaTime <= 0.0f) {
			state = SpellState.Normal;
			Destroy(fireEffectInstance);
			return;
		}
		fireDeltaTime -= Time.deltaTime;
		fireTime -= Time.deltaTime;
		if (fireTime <= 0.0f) {
			// create fireball
			Destroy(fireEffectInstance);
			Vector3 position = (leftThumbTip.position + rightRingTip.position) / 2f;
			GameObject fireball = Instantiate(fireBallPrefab, position, Quaternion.identity);
			// set the sync transform physics authority
			fireball.GetComponent<SyncTransform>().PhysicsAuthority = true;
			state = SpellState.FireBallAccelerate;
			fireBallRigidbody = fireball.GetComponent<Rigidbody>();
			return;
		}
		SetFireEffectPostion();
		Vector3? leftFlatNormal = flatLeftHand();
		Vector3? rightFlatNormal = flatRightHand();
		isLeftFlat = leftFlatNormal.HasValue;
		isRightFlat = rightFlatNormal.HasValue;
		all_fingers_close = allFingersClose();
		if (!isRightFlat && !isLeftFlat && all_fingers_close) {
			fireDeltaTime = fireDeltaTimeStart;
		}
	}

	Rigidbody fireBallRigidbody;
	public float fireBallAccelerationStrength = 100.0f;
	bool hasBeenAccelerated = false;


	void UpdateFireBallAccelerate() {
		if (!hasBeenAccelerated && Vector3.Dot(rightIndexTip.forward, leftIndexTip.forward) > 0.8f) {
			hasBeenAccelerated = true;
		}
		if (hasBeenAccelerated && Vector3.Dot(rightIndexTip.forward, leftIndexTip.forward) < -0.97f) {
			state = SpellState.Normal;
			hasBeenAccelerated = false;
			return;
		}
		if (!hasBeenAccelerated) return;
		Vector3 direction = rightIndexTip.forward + leftIndexTip.forward;
		if (fireBallRigidbody == null) {
			state = SpellState.Normal;
			hasBeenAccelerated = false;
			return;
		}
		fireBallRigidbody.AddForce(fireBallAccelerationStrength * Time.deltaTime * direction, ForceMode.Acceleration);
	}

	const float γ = 0.06f * 0.06f;

	bool allFingersClose() {
		return  (leftIndexTip.position - rightIndexTip.position).sqrMagnitude < γ &&
				(leftMiddleTip.position - rightMiddleTip.position).sqrMagnitude < γ &&
				(leftRingTip.position - rightRingTip.position).sqrMagnitude < 	γ &&
				(leftPinkyTip.position - rightPinkyTip.position).sqrMagnitude < γ;
	}

}
