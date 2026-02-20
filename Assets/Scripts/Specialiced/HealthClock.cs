using UnityEngine;

// This Script reads from a healthbar and displays it as a clock face
public class HealthClock : MonoBehaviour
{
    public Healthbar healthbar;
	public float currentHealth;
	private float maxHealth;
	public Transform bar;


	public void UpdateScale() {
		currentHealth = healthbar.currentHealth;
		maxHealth = healthbar.maxHealth;
		bar.localScale = new Vector3(currentHealth / maxHealth, 1, 1);
	}

	public void UpdateScale(float dummy) {
		UpdateScale();
	}
}
