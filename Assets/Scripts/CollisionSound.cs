using UnityEngine;

public class CollisionSound : MonoBehaviour {
	private AudioSource collisionAudioSource;
	public GameObject soundObject;
	// Start is called once before the first execution of Update after the MonoBehaviour is created

	void Start() {
		collisionAudioSource = GetComponent<AudioSource>();
		if (collisionAudioSource == null) {
			Debug.LogError("CollisionSound: No AudioSource component found on " + gameObject.name);
		}
	}

	private void OnCollisionEnter(Collision collision) {
		// Calculate volume based on collision impact force
		float impactForce = collision.relativeVelocity.magnitude;
		float volume = Mathf.Clamp01(impactForce / 10f); // Adjust divisor for sensitivity
		if (soundObject) {
			GameObject obj = Instantiate(soundObject, transform.position, Quaternion.identity);
			obj.GetComponent<AudioSource>().volume = volume;
			obj.GetComponent<AudioSource>().Play();
			return;
		}
		if (collisionAudioSource == null) return;
		// Play sound with calculated volume
		collisionAudioSource.volume = volume;
		collisionAudioSource.Play();
	}
}
