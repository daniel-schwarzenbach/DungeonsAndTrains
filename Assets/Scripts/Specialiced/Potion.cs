using Unity.VisualScripting;
using UnityEngine;

public class Potion : MonoBehaviour {
	public float healAmount = 50f;
	public GameObject healEffect;
    

    // Update is called once per frame
    void Update() {
        // check if the up direction points almost downwards
		if (Vector3.Dot(transform.up, Vector3.down) > 0.9f) {
			// add health to the player
			Global.myPlayerRepresentation.Healthbar.Heal(healAmount);
			// instantiate heal effect
			Instantiate(healEffect, transform.position, Quaternion.identity);
			// destroy the potion
			Destroy(gameObject);
		}
    }
}
