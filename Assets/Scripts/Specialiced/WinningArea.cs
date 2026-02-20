using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WinningArea : MonoBehaviour {

	Transform playerTransform;
	Collider cachedCollider;


	void Start() {
		cachedCollider = GetComponent<Collider>();
	}


	// only check every second
	float checkTime = 1.0f;
	float checkTimer = 0.0f;

	void Update() {
		checkTimer += Time.deltaTime;
		if (checkTimer < checkTime) return;
		checkTimer = 0.0f;
		if (playerTransform == null) {
			playerTransform = Global.gameManager.Player;
			if (playerTransform == null) return;
		}
		float distanceSqr = (playerTransform.position - transform.position).sqrMagnitude;
		if (distanceSqr < 30f) {
			// check if the player is inside the winning area
			if (cachedCollider.bounds.Contains(playerTransform.position)) {
				Win();
			}
		}
	}

	bool hasWon = false;

	public void Win() {
		if (hasWon) return;
		hasWon = true;
		Global.message = "You Win!";
		Global.gameManager.UnregisterHostListeners();
		// set the scene to scene index 0
		UnityEngine.SceneManagement.SceneManager.LoadScene(0);
	}
}
