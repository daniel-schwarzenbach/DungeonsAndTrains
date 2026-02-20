using UnityEngine;

public class TrainObstacle : MonoBehaviour {
	[Header("References")]
	public Train train;
	public Transform trainForwardPoint;
	[Header("Events")]
	public UnityEngine.Events.UnityEvent onObstacleHit;

	Collider cachedCollider;

	void Start() {
		cachedCollider = GetComponent<Collider>();
	}

	void Update() {
		if (!Global.isHost) return;
		// check if the train ForwardPoint is inside the collider
		if (cachedCollider.bounds.Contains(trainForwardPoint.position)) {
			if (train != null && train.trainState != TrainState.Stopped) {
				train.SetState(TrainState.Stopped);
				train.blockingObject = this.gameObject;
				onObstacleHit.Invoke();
			}
		}
	}
}
