using UnityEngine;

public class VelocityDebug : MonoBehaviour {	
	public Vector3 velocity;
	// get the rigidbody component
	private Rigidbody rb;
	// Start is called before the first frame update
	void Start() {
		rb = GetComponent<Rigidbody>();
	}

    // Update is called once per frame
    void Update() {
		velocity = rb.linearVelocity;
    }
}
