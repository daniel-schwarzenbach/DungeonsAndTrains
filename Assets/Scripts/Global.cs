using UnityEngine;

class Global {

	public static ControllerInput controllerInput;
	public static HandAndControllerInput genericInput;
	public static GameObject ovenObject;
	public static PlayerType playerType = PlayerType.None;
	public static PlayerRepresentation myPlayerRepresentation;

	public static GameManagerDungen gameManager;
	public static bool isHost = false;

	// train velocity field
	public static VelocityField velocityField;

	// message to display
	public static string message = "Welcome";


	// VARIABLES
	public static float interactionDistance = 20.0f;
	// very small difference
	public const float ε = 0.001f;
	
	public const float δ = 0.025f;

	// close position
	public const float σ = 0.04f;
	// approximately at the same position ^2
	public const float δsqrt = δ * δ;

	// close position^2
	public const  float σsqrt = σ * σ;
}