using UnityEngine;

public class DeleteNearFloor : MonoBehaviour {
	// will it be ever destroyed?
	public bool destroy = false;
	public string floorTag = "Floor";
	public string goalTag = "Goal";
	public GameObject DestructionEffect;
	private bool isScheduledForDestruction = false;

	void FixedUpdate() {
		if (!destroy) return;
		if (transform.position.y < -30f) {
			isScheduledForDestruction = true;
			Debug.Log("Too low, selfdestructing");
			SelfDestruct();
		}
	}

	private void OnCollisionEnter(Collision collision) {
		if (!destroy) return;
		// if we hit the floor, destroy this object in 5 seconds
		if (collision.gameObject.tag == goalTag) {
			Debug.Log("Hit Goal, selfdestructing");
			SelfDestruct();
			isScheduledForDestruction = true;
			return;
		}
		if (collision.gameObject.tag == floorTag && !isScheduledForDestruction) {
			Debug.Log("Hit Floor, scheduling selfdestruct in 5s");
			isScheduledForDestruction = true;
			Invoke("SelfDestruct", 5f);
			return;
		}
		
		
	}

	public void SelfDestruct() {
		CancelInvoke("SelfDestruct");
		// instantiate destruction effect
			if (DestructionEffect != null) {
				Instantiate(DestructionEffect, transform.position, Quaternion.identity);
			}
			Destroy(this.gameObject);
	}
}
