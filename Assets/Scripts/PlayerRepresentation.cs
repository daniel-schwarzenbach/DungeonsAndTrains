using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

[RequireComponent(typeof(FollowOtherObject))]
[RequireComponent(typeof(MeshRenderer))]
public class PlayerRepresentation : MonoBehaviour {
	[Header("Player")]
	public GameObject Body;
	public Healthbar Healthbar;
	public GameObject AxtSpawner;
	public GameObject WeaponHolder;


	[Header("Hands")]
	public GameObject leftHandKnightPrefab;
	public GameObject leftHandMagePrefab;
	private GameObject leftHandInstance;

	public GameObject rightHandKnightPrefab;
	public GameObject rightHandMagePrefab;
	private GameObject rightHandInstance;

	[Header("Helmet")]
	public GameObject startingHelmetMagePrefab;
	public GameObject startingHelmetKnightPrefab;
	public GameObject HelmetInstance;

	[Header("Chestplate")]
	public GameObject startingChestplateMagePrefab;
	public GameObject startingChestplateKnightPrefab;
	public GameObject ChestplateInstance;

    


	public void OnPlayerDeath() {
		Debug.Log("Player has died");
	}

	void Start() {
		Global.gameManager.GetComponent<GameManagerDungen>().Players.Add(this.gameObject);
	}

	public void SetPlayer(Transform head, Transform left, Transform right) {
		transform.position = head.position;
		transform.rotation = head.rotation;
		GetComponent<FollowOtherObject>().target = head;
		CreateHands(left, right);
		// deactivate the mesh renderer of the body
		Body.GetComponent<MeshRenderer>().enabled = false;
		GetComponent<MeshRenderer>().enabled = false;
		// instantiate starting whearables
		if (Global.playerType == PlayerType.Knight) {
			HelmetInstance = Instantiate(startingHelmetKnightPrefab, transform.position, transform.rotation);
			ChestplateInstance = Instantiate(startingChestplateKnightPrefab,  Body.transform.position, Body.transform.rotation);
		} else if (Global.playerType == PlayerType.Mage) {
			HelmetInstance = Instantiate(startingHelmetMagePrefab, transform.position, transform.rotation);
			ChestplateInstance = Instantiate(startingChestplateMagePrefab, Body.transform.position, Body.transform.rotation);
		}
		EquipNewWhearable(HelmetInstance, WhearableType.Helmet);
		EquipNewWhearable(ChestplateInstance, WhearableType.Chestplate);
	}


	public void CreateHands(Transform left, Transform right) {
		GameObject leftHandPrefab = null;
		GameObject rightHandPrefab = null;
		if (Global.playerType == PlayerType.Knight) {
			leftHandPrefab = leftHandKnightPrefab;
			rightHandPrefab = rightHandKnightPrefab;
			// activate the knight hand script on the prefabs
			try {
				leftHandKnightPrefab.GetComponent<KnightHand>().isOwner = true;
				rightHandKnightPrefab.GetComponent<KnightHand>().isOwner = true;
			} catch (System.Exception e) {
				Debug.LogError("Knight hand prefabs must have a KnightHand script attached! " + e.Message);
			}
		} else if (Global.playerType == PlayerType.Mage) {
			leftHandPrefab = leftHandMagePrefab;
			rightHandPrefab = rightHandMagePrefab;
		}
		leftHandInstance = Instantiate(leftHandPrefab, left.position, left.rotation);
		rightHandInstance = Instantiate(rightHandPrefab, right.position, right.rotation);
		leftHandInstance.GetComponent<FollowOtherObject>().target = left;
		rightHandInstance.GetComponent<FollowOtherObject>().target = right;
		// chech if it has a deactivate script and deactivate objects if so
		Deactivate deactivateLeft = leftHandInstance.GetComponent<Deactivate>();
		if (deactivateLeft != null) {
			deactivateLeft.DeactivateObjects();
		}
		Deactivate deactivateRight = rightHandInstance.GetComponent<Deactivate>();
		if (deactivateRight != null) {
			deactivateRight.DeactivateObjects();
		}
	}

	public void EquipNewWhearable(GameObject whearableInstance, WhearableType whearableType) {
		// differentiate between helmet and chestplate - free old one first
		if (whearableType == WhearableType.Helmet) {
			// set previous helmet free
			if (HelmetInstance != null && HelmetInstance != whearableInstance) {
				SetWhearableFree(HelmetInstance);
			}
			HelmetInstance = whearableInstance;
		} else if (whearableType == WhearableType.Chestplate) {
			// set previous chestplate free
			if (ChestplateInstance != null && ChestplateInstance != whearableInstance) {
				SetWhearableFree(ChestplateInstance);
			}
			ChestplateInstance = whearableInstance;
		}

		// now activate the follow script
		FollowOtherObject follow = whearableInstance.GetComponent<FollowOtherObject>();
		if (whearableType == WhearableType.Helmet) {
			follow.target = transform;
		} else if (whearableType == WhearableType.Chestplate) {
			follow.target = Body.transform;
		}
		follow.enabled = true;
		
		// deactivate rigidbody and collider
		SyncTransform st = whearableInstance.GetComponent<SyncTransform>();
		st.PhysicsAuthority = true;
		st.isKinematic = true;
		whearableInstance.GetComponent<Collider>().enabled = false;
		// rigidbody is kinematic
		whearableInstance.GetComponent<Rigidbody>().isKinematic = true;

		// deactivate the grabable for ohter players
		Grabable grabable = whearableInstance.GetComponent<Grabable>();
		if (grabable != null) {
			grabable.SetUse();
		}
		
		// disable the model locally
		whearableInstance.GetComponent<Whearable>().model.SetActive(false);
		whearableInstance.GetComponent<AffectedByVelocityField>().enabled = false;
		Debug.Log($"Equipped new whearable: {whearableInstance.name}");
		
		// add armor to the healthbar
		Armor armor = whearableInstance.GetComponent<Armor>();
		if (armor != null) {
			Healthbar.armors.Add(armor);
		} else {
			Debug.LogWarning("Whearable has no Armor component!");
		}

		// update armor value
		Healthbar.UpdateArmor();
	}

	public void SetWhearableFree(GameObject whearableInstance) {
		// deactivate follow script
		whearableInstance.GetComponent<FollowOtherObject>().enabled = false;
		// activate rigidbody and collider
		SyncTransform st = whearableInstance.GetComponent<SyncTransform>();
		st.PhysicsAuthority = true;
		st.isKinematic = false;
		whearableInstance.GetComponent<Rigidbody>().isKinematic = false;
		whearableInstance.GetComponent<Collider>().enabled = true;
		// activate velocity field influence
		whearableInstance.GetComponent<AffectedByVelocityField>().enabled = true;
		// remove armor from the healthbar
		Armor armor = whearableInstance.GetComponent<Armor>();
		if (armor != null) {
			Healthbar.armors.Remove(armor);
		}
		// enable the model locally
		whearableInstance.GetComponent<Whearable>().model.SetActive(true);
		// set grabable free for other players
		Grabable grabable = whearableInstance.GetComponent<Grabable>();
		if (grabable != null) {
			grabable.StopUse();
		}
	}

	public void ActivateAxtSpawner() {
		AxtSpawner.SetActive(true);
		WeaponHolder.SetActive(true);
		WeaponHolder.GetComponent<WeaponRack>().isOwner = true;
	}

	public void Die() {
		// set all whearables free
		if (HelmetInstance != null) {
			SetWhearableFree(HelmetInstance);
		}
		if (ChestplateInstance != null) {
			SetWhearableFree(ChestplateInstance);
		}
	}
}
