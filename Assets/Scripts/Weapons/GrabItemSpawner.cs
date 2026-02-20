using HCIKonstanz.Colibri.Synchronization;
using NUnit.Framework;
using UnityEngine;


public class GrabItemSpawner : MonoBehaviour {
	public GameObject itemPrefab;
	public ControllerInput metaInput;
	private Collider cachedCollider;
	public char hand = 'r';
	bool wasInside = false;

	void Start() {
		metaInput = Global.controllerInput;
		cachedCollider = GetComponent<Collider>();
	}

    // Update is called once per frame
    void Update() {
		bool inside = IsInColider(metaInput.rightController);
		if (wasInside && inside && (metaInput.rightGrip || metaInput.rightTrigger)) {
			wasInside = false;
			SpawnPrefab();
		}
        if (inside && (!metaInput.rightGrip && !metaInput.rightTrigger)) {
			wasInside = true;
		}
	}

	private float yOffset = 0.25f;

	void SpawnPrefab() {
		Vector3 spwanPosition = metaInput.rightController.position + metaInput.rightController.up * yOffset;
		GameObject instance = Instantiate(itemPrefab, spwanPosition, metaInput.rightController.rotation);
		Handle handle = instance.GetComponentInChildren<Handle>();
		handle.input = metaInput;
		handle.InitHandle();
		handle.GripRight();
		handle.offsetUp = yOffset;
		handle.offsetRot = Quaternion.identity;
		handle.isUsedByOtherPlayer = false;
		
	}

	private bool IsInColider(Transform hand) {
		if (cachedCollider == null) return false;
		return cachedCollider.bounds.Contains(hand.position);
	}
}
