using UnityEngine;

public class FixTextureTiling : MonoBehaviour {
    public Renderer rend;
	public bool useZasX = false;
    void Start() {
        if (rend == null) rend = GetComponent<Renderer>();
        if (rend == null) return;
        Vector3 s = transform.lossyScale; // use lossyScale for nested scaling
		Vector2 tiling = new Vector2(s.z, s.y);
        rend.material.mainTextureScale = tiling;
    }
}
