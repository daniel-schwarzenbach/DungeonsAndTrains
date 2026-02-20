using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum DamageType {
	Slash,
	Axe,
	Fire,
	Freeze,
	Mine,
}

public class DamageDealer : MonoBehaviour {
	public UnityEngine.Events.UnityEvent onShieldBlock;
	public bool canBeBlocked = true;
	float coolDownTimer = 0f;
	public float coolDownTime = 0.2f;
	public bool isVelocityBased = false;
	public float damageAmount = 10f;
	public bool isTwoHanded = false;
	public float twoHandedDamageMultiplier = 2.0f;
	public DamageType damageType = DamageType.Slash;	
	public int teamNumber = 0;
	private List<Hurt> damagedObjects = new List<Hurt>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        if (isVelocityBased) {
			InitVelocityBuffer(transform.position);
		}
	}

	void OnCollisionEnter(Collision collision) {
		OnTriggerEnter(collision.collider);
	}

	void OnTriggerEnter(Collider other) {
		// Only the host should handle damage dealing
		if (Global.isHost == false) {
			return;
		}
		if (coolDownTimer > 0f) {
			return;
		}
		// check if the object has the tag shield to ignore damage
		if (canBeBlocked &&other.gameObject.CompareTag("Shield")) {
			// empty damagedObjects list to prevent multiple hits after blocking
			damagedObjects.Clear();
			coolDownTimer = coolDownTime;
			onShieldBlock.Invoke();
			return;
		}
		// Check if the collided object has a Hurt component
		Hurt hurtComponent = other.gameObject.GetComponent<Hurt>();
		if (hurtComponent != null) {
			if (hurtComponent.teamNumber != teamNumber && !hurtComponent.immunities.Contains(damageType)) {
				coolDownTimer = coolDownTime;
				damagedObjects.Add(hurtComponent);

			}
		}
	}

	void DoDamage(Hurt hurtComponent) {
		// Apply damage logic here
		if (hurtComponent.healthbar != null) {
			float damage = damageAmount;
			if (isVelocityBased) {
				float sqrVelocity = CalculateSqrVelocity();
				damage *= sqrVelocity / 100.0f;
			}
			float multiplier = 1.0f;
			if (isTwoHanded) {
				multiplier = twoHandedDamageMultiplier;
			}
			hurtComponent.healthbar.TakeDamage(damage * hurtComponent.multiplier * multiplier, damageType);
		}
		// Trigger onHurt event
		hurtComponent.onHurt.Invoke();
		
	}

	Vector3 lastPosition;
	Vector3[] velocityBuffer;
	int velocityBufferIndex = 0;

	void Update() {
		if (Global.isHost == false) {
			return;
		}
		// process all damaged objects
		foreach (Hurt hurtComponent in damagedObjects) {
			DoDamage(hurtComponent);
		}
		// clear the list after processing all objects
		damagedObjects.Clear();
		if (coolDownTimer > 0f) {
			coolDownTimer -= Time.deltaTime;
		}
		if (isVelocityBased) {
			UpdateVelocity(transform.position);
		}
	}

	public void InitVelocityBuffer(Vector3 initialPosition) {
		velocityBuffer = new Vector3[3];
		lastPosition = initialPosition;
		velocityBufferIndex = 0;
		for (int i = 0; i < velocityBuffer.Length; i++) {
			velocityBuffer[i] = Vector3.zero;
		}
		Debug.Log("Initialized velocity buffer");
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

	float CalculateSqrVelocity() {
		Vector3 averageVelocity = Vector3.zero;
		for (int i = 0; i < velocityBuffer.Length; i++) {
			averageVelocity += velocityBuffer[i];
		}
		averageVelocity /= velocityBuffer.Length;
		return averageVelocity.sqrMagnitude;
	}
	
}
