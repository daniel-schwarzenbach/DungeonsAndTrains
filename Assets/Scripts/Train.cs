using System.Collections.Generic;
using HCIKonstanz.Colibri.Synchronization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Splines;
using UnityEngine.UIElements;

public enum TrainState {
	Moving,
	Stopped,
	Request,
};

public class Train : SyncBehaviour<Train> {

	public UnityEvent onTrainStopped;

	[Header("GameManager")]
	public GameManagerDungen gameManager;

	[Header("Spline Movement")]
	
	public SplineContainer splineContainer;
	[Sync]
	public float splineDistance = 0f;
	[Sync]
	public float position = 0f;

	[Sync]
	bool initialized = false;
	public float speed = 0f;
	public float acceleration = 0.1f;

	public const float friction = 0.01f;

	[Header("Train State")]
	public TrainState trainState = TrainState.Stopped;

	public List<GameObject> ramps;
	public List<GameObject> containers;

	public GameObject blockingObject;

	public Collider trainBox;

	private Vector3 lastPosition;
	private Quaternion lastRotation;

	public BoxConstraint boxConstraint;

	void Start() {
		lastPosition = transform.position;
		lastRotation = transform.rotation;
		splineDistance = splineContainer.CalculateLength();
		UpdateTransform();
		Player = gameManager.Player;
		// set up listener for state changes
		Sync.Receive("TrainState", (System.Action<int>)(newState => {
			SetState((TrainState)newState);
		}));
		Sync.Send("TrainState", (int)TrainState.Request);
	}

	void Initialize() {
		if (initialized) return;
		// only the host should initialize the train
		if (Global.isHost == false) return;
		initialized = true;
		SetState(trainState);
	}

	void OnValidate() {
		if (splineContainer != null) {
			splineDistance = splineContainer.CalculateLength();
			UpdateTransform();
		}
	}
	
    void Update() {
		if (!initialized) {
			Initialize();
		}
		// Update train movement based on its state
		if(trainState == TrainState.Moving) {
			// Only the host should control the train movement
			if (Global.isHost == true) {
				Accelerate();
				UpdatePosition();
			}
			UpdateTransform();
			// CachtPasenger();
			// ApplyMovementToObjects();
		} else if(trainState == TrainState.Stopped) {
			speed = 0f;
			if (Global.isHost == true) {
				CanContinue();
			}
		}
	}

	void UpdatePosition() {
		float dp = speed * Time.deltaTime;
		position += dp;
	}

	


	void UpdateTransform() {
		if(position > splineDistance) {
			position -= splineDistance;
		} else if(position < 0f) {
			position += splineDistance;
		}
		float relativeDistance = position / splineDistance;
		transform.position = splineContainer.EvaluatePosition(relativeDistance);
		transform.forward = splineContainer.EvaluateTangent(relativeDistance);
	}

	
	void Accelerate() {
		// dt · a - dt · v² · f 
		speed += (acceleration - speed * speed * friction) * Time.deltaTime;
	}

	public void SetState(TrainState newState) {
		
		if(newState == TrainState.Request) {
			if(Global.isHost) {
				Sync.Send("TrainState", (int)trainState);
			}
			return;

		}
		else {
			trainState = newState;
		}
		if (Global.isHost) {
			Sync.Send("TrainState", (int)trainState);
		}
		if(trainState == TrainState.Moving) {
			boxConstraint.enabled = true;
			acceleration = 0.0f;
			// deactivate ramps
			foreach(GameObject ramp in ramps) {
				ramp.SetActive(false);
			}
			// activate containers
			foreach(GameObject container in containers) {
				container.SetActive(true);
			}
		} else if(trainState == TrainState.Stopped) {
			
			boxConstraint.enabled = false;
			acceleration = 0f;
			speed = 0f;
			// activate ramps
			foreach(GameObject ramp in ramps) {
				ramp.SetActive(true);
			}
			// deactivate containers
			foreach(GameObject container in containers) {
				container.SetActive(false);
			}
			onTrainStopped.Invoke();
		}
	}

	// Can continue:
	// - Check if the blocking object is still in the way
	// - if not, look that all players are inside the train box
	void CanContinue() {
		if(blockingObject != null) {
			return;
		} 
		// check if all players are inside the train box
		if(gameManager.Players.Count == 0) {
			return;
		}
		// Clean up null players first (iterate backwards to safely remove)
		for (int i = Global.gameManager.Players.Count - 1; i >= 0; i--) {
			if (Global.gameManager.Players[i] == null) {
				Global.gameManager.Players.RemoveAt(i);
			}
		}
		foreach(GameObject player in gameManager.Players) {
			if(!trainBox.bounds.Contains(player.transform.position)) {
				return;
			}
		}
		// all clear, can continue
		SetState(TrainState.Moving);
	}


	Transform Player;
	void CachtPasenger() {
		if (!trainBox.bounds.Contains(Player.transform.position)) {
			gameManager.TeleportToSpawnPoint();
		}
	}
}
