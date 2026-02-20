using UnityEngine;
using System.Collections.Generic;

public class Deactivate : MonoBehaviour {
    public List<GameObject> objectsToDeactivate;

	public void DeactivateObjects() {
		foreach (GameObject obj in objectsToDeactivate) {
			obj.SetActive(false);
		}
	}
}
