using UnityEngine;
using UnityEngine.UIElements;

public enum WhearableType {
	Helmet,
	Chestplate,
}

public class Whearable : MonoBehaviour {
    public WhearableType whearableType;
	public PlayerType playerType;
	public GameObject model;
	private Collider cachedCollider;

	void Start() {
		cachedCollider = GetComponent<Collider>();
	}

	public void PutOn() {
		// mage can only put on mage whearables and knight can only put on knight whearables
		if (Global.playerType != playerType) {
			return;
		}
		Vector3 player = Global.gameManager.Player.position;
		// check if the player is inside the collider
		if (cachedCollider.bounds.Contains(player)) {
			// put on the whearable
			Global.myPlayerRepresentation.EquipNewWhearable(this.gameObject, whearableType);
		}
	}


}
