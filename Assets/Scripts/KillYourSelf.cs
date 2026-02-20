using UnityEngine;

public class KillYourSelf : MonoBehaviour
{
    [Tooltip("Time in seconds before the object destroys itself")]
	public float lifetime = 1f;
	private void Start() {
		Destroy(this.gameObject, lifetime);
	}
}
