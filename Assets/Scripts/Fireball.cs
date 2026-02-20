using UnityEngine;

public class Fireball : MonoBehaviour {
	public GameObject explosionEffect;
	public DamageDealer damageDealer;
	
	void OnCollisionEnter(Collision collision) {
		Instantiate(explosionEffect, transform.position, Quaternion.identity);
		Destroy(this.gameObject);

	}
}
