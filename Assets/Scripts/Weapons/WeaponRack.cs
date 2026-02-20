using System.Collections.Generic;
using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WeaponRack : MonoBehaviour {
	public float snapForce = 10f;
	public float friction = 0.9f;
	public bool isOwner = false;
	public bool isOwnedByHost = true;
	ControllerInput input;
	public Rigidbody weaponRigidBody;
	Handle weaponHandle;

	public List<Handle> watchlist = new List<Handle>();

	Vector3 OffsetPosition;
	Quaternion OffsetRotation;

	

	void OnTriggerEnter(Collider other) {
		if (!isOwner) return;
		if (weaponRigidBody != null) return;
		// check if the other object is a weapon
		Weapon weapon = other.GetComponent<Weapon>();
		if (weapon != null) {
			// get the handle
			Handle handle = weapon.handle;
			if (handle == null) return;
			if (!handle.isUsedByOtherPlayer && (handle.state == HandleState.Idle || handle.state == HandleState.Inside) ) {
				
				/* // place the weapon on the rack
				weaponHandle = handle;
				AddToRack(); */
			} else {
				watchlist.Add(handle);
			}
		}
	}

	void OnTriggerExit(Collider other) {
		if (!isOwner) return;
		// check if the other object is realy outside the trigger
		/* if (other.bounds.Intersects(GetComponent<Collider>().bounds)) {
			return;
		} */
		Weapon weapon = other.GetComponent<Weapon>();
		if (weapon == null) return;
		Handle handle = weapon.handle;
		if (handle == null) return;
		Debug.Log($"WeaponRack: Handle {handle.parentObject.name} exited trigger.");
		// remove from watchlist
		watchlist.Remove(handle);
		// if the handle is the current weapon, remove it from the rack
		/* if (handle == weaponHandle) {
			Debug.Log($"WeaponRack: Removing weapon {handle.parentObject.name} from rack.");
			RemoveFromRack();
		} */
	}

	void AddToRack() {
		// set the physics
		weaponHandle.parentSyncTransform.PhysicsAuthority = true;
		weaponRigidBody = weaponHandle.parentRigidbody;
		weaponRigidBody.useGravity = false;
		// get offsets
		OffsetPosition = weaponHandle.parentTransform.position - this.transform.position;
		OffsetRotation = Quaternion.Inverse(this.transform.rotation) * weaponHandle.parentTransform.rotation;
	}

	void RemoveFromRack() {
		if (weaponRigidBody == null) return;
		// reset the physics
		weaponRigidBody = null;
		weaponHandle = null;
	}



	void Update() {
		if (!isOwner) {
			if (isOwnedByHost && Global.isHost) {
				isOwner = true;
			} else {
				return;
			}
		}
		if (weaponRigidBody == null) {
			// check watchlist for any handles that are idle or inside
			foreach (Handle handle in watchlist) {
				if (!handle.isUsedByOtherPlayer && (handle.state == HandleState.Idle || handle.state == HandleState.Inside)) {
					weaponHandle = handle;
					Debug.Log($"WeaponRack: Adding weapon {weaponHandle.parentObject.name} to rack.");
					watchlist.Clear();
					AddToRack();
					return;
				}
			}
			return;
		} else {
			// check if the weapon is still in the rack
			if (weaponHandle.state != HandleState.Idle && weaponHandle.state != HandleState.Inside) {
				RemoveFromRack();
				return;
			}
		}
		if (weaponHandle.isUsedByOtherPlayer) {
			RemoveFromRack();
			return;
		}
		// grab area logic
		if (input == null) {
			input = Global.controllerInput;
			if (input == null) return;
		}
		
		if (IsInColider(input.leftController) &&(input.leftGrip || input.leftTrigger)) {
			weaponHandle.GripLeft();
			RemoveFromRack();
			return;
		} else if (IsInColider(input.rightController) &&(input.rightGrip || input.rightTrigger)) {
			weaponHandle.GripRight();
			RemoveFromRack();
			return;
		}
		
		// check if the weapon is still valid
		if (weaponHandle.state == HandleState.Idle || weaponHandle.state == HandleState.Inside) {
			// keep the weapon on the rack
		} else {
			// remove the weapon from the rack
			RemoveFromRack();
			return;
		}
		// move the weapon with the rack
		Vector3 targetPosition = this.transform.position + OffsetPosition;
		Quaternion targetRotation = this.transform.rotation * OffsetRotation;
		weaponRigidBody.Move(targetPosition, targetRotation);
		weaponRigidBody.transform.position = targetPosition;
		weaponRigidBody.transform.rotation = targetRotation;
		
		// apply friction
		weaponRigidBody.linearVelocity *= (1f - friction * Time.deltaTime);
		weaponRigidBody.angularVelocity *= (1f - friction * Time.deltaTime);
		
	}

	bool IsInColider(Transform controller) {
		if (controller == null) return false;
		Collider col = GetComponent<Collider>();
		return col.bounds.Contains(controller.position);
	}
}
