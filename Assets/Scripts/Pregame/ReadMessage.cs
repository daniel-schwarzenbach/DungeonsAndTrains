using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class ReadMessage : MonoBehaviour {
	// Text mehs pro component
	public TextMeshPro textMesh;
	void Awake() {
		textMesh = GetComponent<TextMeshPro>();
	}

	void Start() {
		textMesh.text = Global.message;
	}
}
