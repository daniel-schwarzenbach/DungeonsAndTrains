using UnityEngine;

public class OnlyRotateY : MonoBehaviour {

    // Update is called once per frame
    void Update() {
        Quaternion angle = transform.rotation;
		angle.x = 0f;
		angle.z = 0f;
		transform.rotation = angle;
    }
}
