using HCIKonstanz.Colibri.Synchronization;
using Unity.VisualScripting;
using UnityEngine;

public class Emitter : MonoBehaviour {
	public GameObject particlePrefab;
    public float angle = 20f;
	public float force = 10f;
	[Tooltip("Number of particles to emit in a second")]
	public float count = 10f;
	public bool emitting = true;

	private float timeTillNextEmit = 0f;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		timeTillNextEmit += 1f / count;
	}

    // Update is called once per frame
    void Update() {
		timeTillNextEmit -= Time.deltaTime;
		if (emitting && timeTillNextEmit <= 0f) {
			timeTillNextEmit += 1f / count;
			float δ = 0.05f;
			float dx = Random.Range(-δ, δ);
			float dy = Random.Range(-δ, δ);
			Vector3 position = transform.position + transform.right * dx + transform.up * dy;
			GameObject particle = Instantiate(particlePrefab, position, transform.rotation);
			// give it physics authority
			particle.GetComponent<SyncTransform>().PhysicsAuthority = true;	
			// Randomize the angle within the specified range
			float θ = Random.Range(-angle / 2f, angle / 2f);
			float φ = Random.Range(-angle / 2f, angle / 2f);
			particle.transform.Rotate(φ, θ, 0f);
			particle.GetComponent<Rigidbody>().AddForce(particle.transform.forward * force, ForceMode.Impulse);
		}
    }
}
