using HCIKonstanz.Colibri.Synchronization;
using Unity.VisualScripting;
using UnityEngine;

public class AutoGoToOven : MonoBehaviour {
	public GameObject soundEffect;
	public float initalUpwardForce = 0.2f;
	// fuel to add to oven
	public float fuel = 0.15f;
	// delay in seconds before going to oven
    public const float delay = 1.0f;
	private float timer = delay;
	// distance to oven to trigger going to oven
	public const float triggerDistance = 2.0f;
	// max tim to reach oven in seconds
	public const float maxTimeToOven = 5.0f;
	private float timeToOven = maxTimeToOven;
	// force per second applied to object to go to oven
	public  float forcePerSecond = 5.0f;
	private Rigidbody rb;

	private SyncTransform syncTransform;

	// Start is called before the first frame update
	string stId;

	void Start() {
		rb = GetComponent<Rigidbody>();
		syncTransform = GetComponent<SyncTransform>();
		stId = syncTransform.Id;
		//Sync.Receive("DestroyObject", (System.Action<string>)DestroyListener);
		if (!Global.isHost) return;
		syncTransform.PhysicsAuthority = true;
				
	}

	void DestroyListener(string id) {
		if (id != stId) return;
		Sync.Unregister("DestroyObject", (System.Action<string>)DestroyListener);
		Destroy(gameObject);
		
	}
	

    // Update is called once per frame
    void Update() {
		if (!Global.isHost) return;
		if (timer > 0) {
			timer -= Time.deltaTime;
			// add a force in the y-direction
			if (timer < 0) {
				rb.useGravity = false;
				rb.AddForce(Vector3.up * initalUpwardForce, ForceMode.Impulse);
			}
			return;
		}
		if (Global.ovenObject != null) {
			Vector3 toOven = Global.ovenObject.transform.position - transform.position;
			rb.AddForce(forcePerSecond * Time.deltaTime * toOven, ForceMode.Acceleration);
			if (toOven.magnitude < triggerDistance) {
				Global.ovenObject.GetComponent<Offen>().AddFuel(fuel);
				Instantiate(soundEffect, transform.position, Quaternion.identity);
				
				/* Sync.Send("DestroyObject", stId);
				Sync.Unregister("DestroyObject", (System.Action<string>)DestroyListener); */
				Destroy(gameObject, 0.1f);
				gameObject.SetActive(false);
				return;
			}
			timeToOven -= Time.deltaTime;
			if (timeToOven <= 0) {
				Global.ovenObject.GetComponent<Offen>().AddFuel(fuel);
				Instantiate(soundEffect, transform.position, Quaternion.identity);
				
				/* Sync.Send("DestroyObject", stId);
				// unregister listener
				Sync.Unregister("DestroyObject", (System.Action<string>)DestroyListener); */
				Destroy(gameObject, 0.1f);
				gameObject.SetActive(false);
				return;
			}

		}

    }
}
