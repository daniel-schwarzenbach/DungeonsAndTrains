using UnityEngine;

public class CountGoal : MonoBehaviour {
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	public GameManager gameManager;
	void OnCollisionEnter(Collision collision) {
		if (collision.gameObject.tag == "Ball") {
			gameManager.OnGoalScored();
		}
	}
}
