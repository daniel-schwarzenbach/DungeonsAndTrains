using UnityEngine;

public class FireSpawnEffect : MonoBehaviour {
	float startScale = 0.01f;
	float endScale = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        transform.localScale = Vector3.one * startScale;
    }

    // Update is called once per frame
    void Update() {
        int randomValue = Random.Range(0, 4);
		switch(randomValue) {
			case 0:
				transform.localScale *= 0.95f;
				break;
			case 1:
				transform.localScale *= 1.2f;
				break;
			case 2:
				transform.localScale *= 0.7f;
				break;
			case 3:
				transform.localScale *= 1.5f;
				break;
		}
		if(transform.localScale.x >= endScale) {
			transform.localScale = Vector3.one * endScale;
		}
	}
}
