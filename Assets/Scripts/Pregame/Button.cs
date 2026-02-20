using UnityEngine;
using UnityEngine.Events;

public class MenuButton : MonoBehaviour
{
// -------- PUBLIC MEMBERS --------

	[Header("Input")]
	// game manager to tell about selection
	public HandAndControllerInput hcInput;
	public UnityEvent OnSelected;

	// -------- PRIVATE MEMBERS --------
	
	private SelectionState currentState = SelectionState.None;
	

	// Cached components
	private Renderer cachedRenderer;
	private Collider cachedCollider;
	
	
	private LineRenderer leftLineRenderer;
	private LineRenderer rightLineRenderer;
	Color startcolor = new Color(1f, 1f, 0f, 0.0f);
	Color endcolor = new Color(1f, 1f, 0f, 1f);

	private char hand = 'n'; // 'l' for left, 'r' for right, 'n' for none
	void Start() {
		cachedRenderer = GetComponent<Renderer>();
		cachedCollider = GetComponent<Collider>();
		
		// Create line renderer for left controller
		leftLineRenderer = CreateLineRenderer("LeftControllerRay");
		
		// Create line renderer for right controller
		rightLineRenderer = CreateLineRenderer("RightControllerRay");
	}

	private LineRenderer CreateLineRenderer(string name) {
		GameObject rayObject = new GameObject(name);
		rayObject.transform.SetParent(transform);
		
		LineRenderer lr = rayObject.AddComponent<LineRenderer>();
		lr.startWidth = 0.01f;
		lr.endWidth = 0.01f;
		lr.material = new Material(Shader.Find("Sprites/Default"));
		lr.material.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
		lr.startColor = Color.yellow;
		lr.endColor = Color.yellow;
		lr.enabled = false;
		
		return lr;
	}

	// Update is called once per frame
	void Update() {
		// make sure rays are disabled
		leftLineRenderer.enabled = false;
		rightLineRenderer.enabled = false;
		
		UpdateSelection();
	}

	// update function for controller
	void UpdateSelection() {

		bool pointingRight = PointsColider(hcInput.right, rightLineRenderer);
		bool pointingLeft = PointsColider(hcInput.left, leftLineRenderer);
		bool pressingRight = hcInput.rightPressed;
		bool pressingLeft = hcInput.leftPressed;
		
		bool pointingEither = pointingLeft || pointingRight;


		switch (currentState) {
			case SelectionState.None:
				if (pointingEither) {
					Highlight();
				}
				break;

			case SelectionState.Highlighted:
				if (pointingEither) {
					if (pointingRight && pressingRight) {
						Select('r');
					} else if (pointingLeft && pressingLeft) {
						Select('l');
					}
				}
				else {
					Neutralize();
				}
				break;

			case SelectionState.Selected:
				if (!pressingLeft && hand == 'l' ||
				 		!pressingRight && hand == 'r') {
					if (pointingEither) {
						Highlight();
					}
					else {
						Neutralize();
					}
				}
				break;
		}
	}

	private bool PointsColider(Transform controller, LineRenderer lineRenderer) {
		// first check if the controller is inside the collider bounds
		if (controller == null) return false;
		if (cachedCollider == null) return false;
		Ray ray = new Ray(controller.position, controller.forward);
		RaycastHit hitInfo;
		if (cachedCollider.Raycast(ray, out hitInfo, Mathf.Infinity)) {
			DrawRay(ray.origin, hitInfo.point, lineRenderer);
			return true;
		}
		lineRenderer.enabled = false;
		return false;
	}

	private void DrawRay(Vector3 start, Vector3 end, LineRenderer lineRenderer) {
		lineRenderer.enabled = true;
		lineRenderer.SetPosition(0, start);
		lineRenderer.SetPosition(1, end);
		// reduce alpha of the start color
		lineRenderer.startColor = startcolor;
		lineRenderer.endColor = endcolor;
	}

	public void Neutralize() {
		// if currently selected, deselect first
		if (currentState == SelectionState.Selected) {
			Deselect();
		}
		currentState = SelectionState.None;
	}

	private void Highlight() {
		// if currently selected, deselect first
		if (currentState == SelectionState.Selected) {
			Deselect();
		}
		currentState = SelectionState.Highlighted;
	}

	private void Select(char selectingHand) {
		hand = selectingHand;
		currentState = SelectionState.Selected;
		OnSelected.Invoke();
	}

	public void Deselect() {
		hand = 'n';
	}

	private void SetMaterial(Material material) {
		if (cachedRenderer != null && material != null) {
			cachedRenderer.material = material;
		}
	}
}
