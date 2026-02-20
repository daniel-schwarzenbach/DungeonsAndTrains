using System;
using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class GameManager : MonoBehaviour {

	[Header("Controller Settings")]
	public Transform rightController;
	public Transform leftController;

	

	public Transform rightIndexFinger;
	public Transform leftIndexFinger;

	

	public OVRHand rightHandOVR;
	public OVRHand leftHandOVR;

	public Transform leftThumbPoint;
	public Transform rightThumbPoint;
	public Transform Player;

	public GameObject PlayerRig;

	[Tooltip("Spawn In the Balls")]
	public Transform BallsSpawnPoint1;
	public Transform BallsSpawnPoint2;
	public Transform BallsSpawnPoint3;
	public GameObject BallPrefab;
	public GameObject BallSinglePlayerPrefab;

	

	[Header("Player Identification")]
	public List<GameObject> EnableOnHello;
	[Tooltip("Spawn Point of the Keeper")]
	public Transform SpawnPoint1;
	[Tooltip("Spawn Point of the Thrower/Baller")]
	public Transform SpawnPoint2;
	// 1 Or 2 depending on the player
	public int playerID = -1;
	public bool isBaller;
	public GameObject P1Head;
	[Tooltip("Player 2")]
	public GameObject P2Head;

	public GameObject P0GloveLeft;
	public GameObject P0GloveRight;



	[Header("Goal")]

	public GameObject KeeperGloveLeft;
	public GameObject KeeperGloveRight;

	public GameObject ThowerGloveLeft;
	public GameObject ThowerGloveRight;

	public GameObject goalCelebration;

	public ScoreBoard scoreBoard;

	[Header("Meta Quest Input States")]
	[Tooltip("Read only")]

	
	public bool handsAreTracked = false;
	public bool leftHandIsTracked = false;
	public bool rightHandIsTracked = false;

	[Tooltip("Toggle")]
	public bool leftTriggerPressed = false;
	public bool rightTriggerPressed = false;
	public bool leftFingerPinched = false;
	public bool rightFingerPinched = false;

	[Tooltip("Continuous")]
	public bool leftTriggerPressing = false;
	public bool rightTriggerPressing = false;
	public bool leftFingerPinching = false;
	public bool rightFingerPinching = false;
	public Vector2 leftThumbstick;
	public Vector2 rightThumbstick;

	private float lastLeftTriggerState = 0.0f;
	private float lastRightTriggerState = 0.0f;
	
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	

	bool wasLeftFingerPinching = false;
	bool wasRightFingerPinching = false;
	const float toogleTime = 0.2f;
	float leftToogleTime = 0.0f;
	float rightToogleTime = 0.0f;

	private List<GameObject> BallsInPlay;


	void Start() {
		Sync.Receive("SetBallsToInterpolate", (Action<int>)SetBallsToInterpolate);
		BallsInPlay = new List<GameObject>();
		SpawnNewBalls(true /* single player */);
		Sync.Receive("GetPlayerID", (Action<int>)ID_Listener);
		Sync.Send("Hello", 0);
		Sync.Receive("Hello", (Action<int>)Hello);
	}

	void Hello(int dummy) {
		Sync.Unregister("Hello", (Action<int>)Hello);
		Sync.Send("Hello", 0);
		foreach (GameObject go in EnableOnHello) {
			go.SetActive(true);
		}

	}

	void SpawnNewBalls(bool singlePlayer = false) {
		// only spawn balls when the are no other balls already in play
		if (BallsInPlay.Count > 0) return;
		if (!singlePlayer && !isBaller) return;
		// spawn in balls
		GameObject Ball = singlePlayer ? BallSinglePlayerPrefab : BallPrefab;
		if (BallPrefab != null) {
			GameObject ball1 = Instantiate(Ball, BallsSpawnPoint1.position, BallsSpawnPoint1.rotation);
			GameObject ball2 = Instantiate(Ball, BallsSpawnPoint2.position, BallsSpawnPoint2.rotation);
			GameObject ball3 = Instantiate(Ball, BallsSpawnPoint3.position, BallsSpawnPoint3.rotation);
			BallsInPlay.AddRange(new GameObject[] { ball1, ball2, ball3 });
			foreach (GameObject ball in BallsInPlay) {
				ball.GetComponent<Throwable>().gm = this;
				// if the user initiates the ball he is also responsible for its destruction
				ball.GetComponent<DeleteNearFloor>().destroy = true;
				Rigidbody rb = ball.GetComponent<Rigidbody>();
				if (rb != null) {
					rb.useGravity = true;
					rb.interpolation = RigidbodyInterpolation.Interpolate;
					
				}
			}
			if (!singlePlayer) {
				Sync.Send("SetBallsToInterpolate", 0);
			}
		}
	}

	void SetBallsToInterpolate(int dummy) {
		if (isBaller) return;
		// find all balls in the scene
		GameObject[] existingBalls = GameObject.FindGameObjectsWithTag("Ball");
		foreach (GameObject ball in existingBalls) {
			Rigidbody rb = ball.GetComponent<Rigidbody>();
			if (rb != null) {
				rb.interpolation = RigidbodyInterpolation.Interpolate;
			}
		}
	}

	void DestroyBalls() {
		foreach (GameObject ball in BallsInPlay) {
			if (ball != null) {
				Destroy(ball);
			}
		}
		BallsInPlay.Clear();
		// make sure no balls are left in the scene
		GameObject[] existingBalls = GameObject.FindGameObjectsWithTag("Ball");
		foreach (GameObject ball in existingBalls) {
			Destroy(ball);
		}
	}

	public void SetPlayerID(int id) {
		playerID =  id;
		// unregister listener to avoid multiple calls
		Sync.Unregister("GetPlayerID", (Action<int>)ID_Listener);
		// inform the other player about this player's ID
		Sync.Send("GetPlayerID", playerID == 1 ? 2 : 1);
		SetUpPlayerRole();
	}

	void SetUpPlayerRole() {
		// disable all hello objects if not null
		foreach (GameObject go in EnableOnHello) {
			if(go) go.SetActive(false);
		}
		// clear existing balls
		DestroyBalls();
		// destroy P0 gloves
		Destroy(P0GloveLeft);
		Destroy(P0GloveRight);
		// player1 starts as keeper and player2 as baller
		SetKeeper(1);
		if (playerID == 1) {
			Debug.Log("Syncing Models for Player 1");
			SetSpawnToSpawnPoint(SpawnPoint1);
			P1Head.GetComponent<MeshRenderer>().enabled = false;
			P1Head.GetComponent<SyncTransform>().UseLocalTransform = true;
			P1Head.transform.position = Player.position;
			P1Head.transform.rotation = Player.rotation;
			KeeperGloveLeft.GetComponent<SyncTransform>().UseLocalTransform = true;
			KeeperGloveRight.GetComponent<SyncTransform>().UseLocalTransform = true;
			// listen for swap places event
			Sync.Receive("SwapPlaces", (Action<int>)SwapPlacesListener);
			
		} else if (playerID == 2) {
			isBaller = true;
			Debug.Log("Syncing Models for Player 2");
			SetSpawnToSpawnPoint(SpawnPoint2);
			P2Head.GetComponent<MeshRenderer>().enabled = false;
			P2Head.GetComponent<SyncTransform>().UseLocalTransform = true;
			P2Head.transform.position = Player.position;
			P2Head.transform.rotation = Player.rotation;
			SpawnNewBalls();
		}
	}

	private void ID_Listener(int recievedPlayerID) {
		Debug.Log("Received PlayerID: " + recievedPlayerID);
		playerID = recievedPlayerID;
		SetUpPlayerRole();
	}

	// Update is called once per frame
	void Update() {

		
		GetControllers();
		
		if (leftHandOVR != null && leftHandOVR.IsTracked) {
			GetLeftHand();
			leftHandIsTracked = true;
		} else {
			leftHandIsTracked = false;
		}

		if (rightHandOVR != null && rightHandOVR.IsTracked) {
			GetRightHand();
			rightHandIsTracked = true;
		} else {
			rightHandIsTracked = false;
		}
		handsAreTracked = leftHandIsTracked && rightHandIsTracked;
		
		
		// if the tumbs are close enough we want to move in the direction the player is looking
		MoveWithMerkelraute();
/* 		if (sync_once) {
			SyncModels();
			sync_once = false;
		} */
		SyncModels();
		CheckBalls();
	}

	void GetControllers() {
		// get thumbstick values
		leftThumbstick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
		rightThumbstick = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick);
		// get current trigger state
		float currentLeftTriggerState = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger);
		float currentRightTriggerState = OVRInput.Get(OVRInput.Axis1D.SecondaryIndexTrigger);
		// check for left trigger press
		if (currentLeftTriggerState > Global.ε) {
			leftTriggerPressing = true;
		}
		else {
			leftTriggerPressing = false;
		}
		// check for toggle press
		if (currentLeftTriggerState > Global.ε && 
				lastLeftTriggerState <= Global.ε && 
				!leftTriggerPressed) {
			leftTriggerPressed = true;
		}
		else {
			leftTriggerPressed = false;
		}
		// check for right trigger press
		if (currentRightTriggerState > Global.ε) {
			rightTriggerPressing = true;
		}
		else {
			rightTriggerPressing = false;
		}
		// check for toggle press
		if (	currentRightTriggerState > Global.ε && 
				lastRightTriggerState <= Global.ε && 
				!rightTriggerPressed) {
			rightTriggerPressed = true;
		} else {
			rightTriggerPressed = false;
		}
		lastRightTriggerState = currentRightTriggerState;
		lastLeftTriggerState = currentLeftTriggerState;
	}

	void GetLeftHand() {
		// check for pinching with left hand
		float leftPinchStrength = leftHandOVR.GetFingerPinchStrength(OVRHand.HandFinger.Index);
		leftFingerPinching = leftPinchStrength > 0.8f;
		// get pinching strength
		
		// check for toggle press
		if (leftFingerPinching && !wasLeftFingerPinching && leftToogleTime <= 0.0f) {
			leftFingerPinched = true;
			leftToogleTime = toogleTime;
		}
		else {
			leftFingerPinched = false;
			leftToogleTime -= Time.deltaTime;
		}
		wasLeftFingerPinching = leftFingerPinching;
	}

	void GetRightHand() {
		// check for pinching with right hand
		float rightPinchStrength = rightHandOVR.GetFingerPinchStrength(OVRHand.HandFinger.Index);
		rightFingerPinching = rightPinchStrength > 0.8f;
		// check for toggle press
		if (rightFingerPinching && !wasRightFingerPinching && rightToogleTime <= 0.0f) {
			rightFingerPinched = true;
			rightToogleTime = toogleTime;
		}
		else {
			rightFingerPinched = false;
			rightToogleTime -= Time.deltaTime;
		}
		wasRightFingerPinching = rightFingerPinching;
	}

	float moveSpeed = 2f;
	float distanceTheshold = 0.03f;

	// mittels merkel raute kann der spieler sich vorwaerts bewegen
	private void MoveWithMerkelraute() {
		// check distance between thumb points
		if (leftThumbPoint == null || rightThumbPoint == null || PlayerRig == null) return;
		float thumbDistance = Vector3.Distance(leftThumbPoint.position, rightThumbPoint.position);
		if (thumbDistance > distanceTheshold) return;
		// check distance between index fingers
		if (Vector3.Distance(leftIndexFinger.position, rightIndexFinger.position) > distanceTheshold) return;
		// check if the fingers are not not pinching
		if (leftFingerPinching || rightFingerPinching) return;
		// get the direction the player is looking
		Vector3 forward = Player.forward;
		forward.y = 0;
		// move the player rig in that direction
		PlayerRig.transform.position += forward.normalized * moveSpeed * Time.deltaTime;
	}

	private void SyncModels() {
		if (playerID == 1) {
			P1Head.transform.position = Player.position;
			P1Head.transform.rotation = Player.rotation;
	
		} else if (playerID == 2) {
			P2Head.transform.position = Player.position;
			P2Head.transform.rotation = Player.rotation;
		}
		if (playerID > 0) {
			
			if (!isBaller) {
				KeeperGloveLeft.transform.position = leftController.position;
				KeeperGloveLeft.transform.rotation = leftController.rotation;
				KeeperGloveRight.transform.position = rightController.position;
				KeeperGloveRight.transform.rotation = rightController.rotation;
			} else {
				ThowerGloveLeft.transform.position = leftController.position;
				ThowerGloveLeft.transform.rotation = leftController.rotation;
				ThowerGloveRight.transform.position = rightController.position;
				ThowerGloveRight.transform.rotation = rightController.rotation;
			}
		} else {
			// playerID == 0, show P0 gloves
			P0GloveLeft.transform.position = leftController.position;
			P0GloveLeft.transform.rotation = leftController.rotation;
			P0GloveRight.transform.position = rightController.position;
			P0GloveRight.transform.rotation = rightController.rotation;
		}
	}

	public void OnGoalScored() {
		if(scoreBoard != null && playerID > 0) {
			int otherPlayerID = (playerID == 1) ? 2 : 1;
			scoreBoard.add_score(isBaller ? playerID : otherPlayerID);
		}
		Quaternion rotation = Quaternion.Euler(-90f, 0, 0);
		Instantiate(goalCelebration, new Vector3(17f, 0, 0), rotation);
	}

	private void CheckBalls() {
		// single player mode
		if (playerID < 1) {
			BallsInPlay.RemoveAll(ball => ball == null);
			if (BallsInPlay.Count > 0) return;
			SpawnNewBalls(true /* single player */);
			return;
		}
		// multiplayer mode
		if (isBaller == false) return;
		// remove destroyed balls from the list
		BallsInPlay.RemoveAll(ball => ball == null);
		// if no balls are left, tell the other player to swap places
		if (BallsInPlay.Count == 0) {
			Sync.Receive("SwapPlaces", (Action<int>)SwapPlacesListener);
			Sync.Send("SwapPlaces", 1);
		}
	}

	// change the position of the PlayerRig so that the X and Z coordinates of the Player match the spawn point
	private void SetSpawnToSpawnPoint(Transform Point) {
		Vector3 pos = Point.position - (PlayerRig.transform.position - Player.transform.position);
		pos.y = Point.position.y;
		PlayerRig.transform.position = pos;
		PlayerRig.transform.rotation = Point.rotation;
	}

	private void SwapPlacesListener(int dummy) {
		// swap places
		
		// if is thrower, become keeper
		if (isBaller && dummy == 0) {
			SetSpawnToSpawnPoint(SpawnPoint1);
			isBaller = false;
			ChangeKeeper();
		// if is keeper, become thrower
		} else if (dummy == 1) {
			Sync.Unregister("SwapPlaces", (Action<int>)SwapPlacesListener);
			Sync.Send("SwapPlaces", 0);
			SetSpawnToSpawnPoint(SpawnPoint2);
			// become thrower
			isBaller = true;
			DestroyBalls();
			SpawnNewBalls();
			ChangeKeeper();
		}
		
	}


	void SetKeeper(int pId) {
		int k_layer = LayerMask.NameToLayer("Keeper");
		if (pId == 1) {
			P1Head.layer = k_layer;
			// also set the childrens layers
			foreach (Transform child in P1Head.transform) {
				child.gameObject.layer =  k_layer;
			}
		} else if (pId == 2) {
			P2Head.layer =  k_layer;
			// also set the childrens layers
			foreach (Transform child in P2Head.transform) {
				child.gameObject.layer =  k_layer;
			}
		}
	}

	void UnsetKeeper(int pId) {
		int p_layer = LayerMask.NameToLayer("Player");
		if (pId == 1) {
			P1Head.layer = p_layer;
			// also set the childrens layers
			foreach (Transform child in P1Head.transform) {
				child.gameObject.layer = p_layer;
			}
		} else if (pId == 2) {
			P2Head.layer = p_layer;
			// also set the childrens layers
			foreach (Transform child in P2Head.transform) {
				child.gameObject.layer = p_layer;
			}
		}
	}

	void ChangeKeeper() {
		int otherPlayerID = (playerID == 1) ? 2 : 1;
		KeeperGloveLeft.GetComponentInChildren<MaterialChanger>()?.Set(!isBaller ? playerID : otherPlayerID);
		KeeperGloveRight.GetComponentInChildren<MaterialChanger>()?.Set(!isBaller ? playerID : otherPlayerID);
		ThowerGloveLeft.GetComponentInChildren<MaterialChanger>()?.Set(isBaller ? playerID : otherPlayerID);
		ThowerGloveRight.GetComponentInChildren<MaterialChanger>()?.Set(isBaller ? playerID : otherPlayerID);
		if (isBaller) {
			UnsetKeeper(playerID);
			SetKeeper((playerID == 1) ? 2 : 1);
			KeeperGloveLeft.GetComponent<SyncTransform>().UseLocalTransform = false;
			KeeperGloveRight.GetComponent<SyncTransform>().UseLocalTransform = false;
			ThowerGloveLeft.GetComponent<SyncTransform>().UseLocalTransform = true;
			ThowerGloveRight.GetComponent<SyncTransform>().UseLocalTransform = true;
		// player is keeper
		} else {
			SetKeeper(playerID);
			UnsetKeeper((playerID == 1) ? 2 : 1);
			KeeperGloveLeft.GetComponent<SyncTransform>().UseLocalTransform = true;
			KeeperGloveRight.GetComponent<SyncTransform>().UseLocalTransform = true;
			ThowerGloveLeft.GetComponent<SyncTransform>().UseLocalTransform = false;
			ThowerGloveRight.GetComponent<SyncTransform>().UseLocalTransform = false;

		}
	}


	
}
