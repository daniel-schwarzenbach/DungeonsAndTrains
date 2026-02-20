using UnityEngine;

// provides a simple way to mark objects for destruction
public class DestoyOnDemand : MonoBehaviour {
    public void DestroyNow() {
		Destroy(gameObject);
	}

	public void DestroyAfterDelay(float delay) {
		Destroy(gameObject, delay);
	}
}
