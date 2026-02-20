using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class Hurt : MonoBehaviour {
	public float multiplier = 1.0f;
    public Healthbar healthbar;
	public int teamNumber = 0;
	// events
	public UnityEvent onHurt;
	// list of damage types immunities
	public List<DamageType> immunities;
}
