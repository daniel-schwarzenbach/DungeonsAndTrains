using System.Collections.Generic;
using UnityEngine;

public class MaterialChanger : MonoBehaviour{
	public List<Material> materials;
	private Renderer rend;

	private int materialIndex = 0;
    void Start() {
        // Get the Renderer component from the GameObject
		rend = GetComponent<Renderer>();
		// Change the material to material1 at the start
		// rend.material = material1;
    }

    
	public void Set(int index) {
		if (index < 0 || index >= materials.Count) {
			Debug.LogWarning("Material index out of range");
			return;
		}
		materialIndex = index;
		rend.material = materials[materialIndex];
	}
}
