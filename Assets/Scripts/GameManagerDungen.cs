using System.Collections.Generic;
using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

public enum PlayerType {
	Knight,
	Mage,
	None
}

public class GameManagerDungen : MonoBehaviour {

	[Header("Transforms")]

	public Transform PlayerRig;

	public Transform Player;
	public Transform leftController;
	public Transform rightController;

	[Header("Settings")]
    public PlayerType playerType = PlayerType.Knight;
	public List<GameObject> knightObjects;
	public List<GameObject> mageObjects;

	public GameObject playerRepresentationPrefab;

	public HealthClock healthClock;

	public List<GameObject> Players;
	

	public Transform spawnPoint;
	int myTimestamp = 0;
    void Start() {
		if (Global.playerType != PlayerType.None) {
			playerType = Global.playerType;
		} else {
			Global.playerType = playerType;
		}
		Global.gameManager = this;
       	UpdatePlayerType();
	   	// add a new Player
	   	GameObject playerRep = Instantiate(playerRepresentationPrefab, Player.position, Player.rotation);
		PlayerRepresentation playerRepScript = playerRep.GetComponent<PlayerRepresentation>();
	   	playerRepScript.SetPlayer(Player, leftController, rightController);
		// add the die function to the healthbar
		playerRepScript.Healthbar.onHealthDepleted.AddListener(Die);
		// add the healthbar to the health clock
		healthClock.healthbar = playerRepScript.Healthbar;
		// only the player is allowed to kill themselves
		playerRepScript.Healthbar.isAllowedToKill = true;
		healthClock.UpdateScale();
		playerRepScript.Healthbar.onDamageReceived.AddListener(OnDamageReceived);

		
		Global.myPlayerRepresentation = playerRepScript;
		if (playerType == PlayerType.Knight) {
			Global.myPlayerRepresentation.ActivateAxtSpawner();
		}
	   	// send message to all other clients to make up who the current host is
		Global.isHost = false;
		Invoke(nameof(AmIHost), 11f);
		// if there is already a host, tell me that I'm not the host
		// get the current timestamp in seconds
		myTimestamp = (int)(System.DateTime.UtcNow.Ticks / System.TimeSpan.TicksPerSecond);
	   	Sync.Send("WhoIsHost", myTimestamp);
		// listen for messages about who is the host
		Sync.Receive("WhoIsHost", (System.Action<int>)WhoIsHost);
		Sync.Receive("NewHost", (System.Action<float>)NewHost);
	}

	bool receivedHostInfo = false;

	void WhoIsHost(int otherTimestamp) {
		receivedHostInfo = true;
		// been told that I'm not the host
		if(otherTimestamp < myTimestamp) {
			Sync.Unregister("WhoIsHost", (System.Action<int>)WhoIsHost);
			Global.isHost = false;
			Debug.Log("I am not the host");
			// Teleport to spawn point
			TeleportToPoint(spawnPoint);
		// a new player joined and I'm the host
		} else if(otherTimestamp  == myTimestamp) {
			// tie, generate a new timestamp and send it again
			myTimestamp -= Random.Range(1, 100);
			Sync.Send("WhoIsHost", myTimestamp);
		}
		else {
			Sync.Send("WhoIsHost", myTimestamp);
			Global.isHost = true;
		}
	}

	void AmIHost() {
		if (!receivedHostInfo) {
			Global.isHost = true;
		}
	}

	void Update() {
		
	}


	public void UpdatePlayerType() {
		if (playerType == PlayerType.Knight) {
			foreach (GameObject obj in knightObjects) {
				obj.SetActive(true);
			}
			foreach (GameObject obj in mageObjects) {
				Destroy(obj);
			}
		} else if (playerType == PlayerType.Mage) {
			foreach (GameObject obj in mageObjects) {
				obj.SetActive(true);
			}
			foreach (GameObject obj in knightObjects) {
				Destroy(obj);
			}
		}
	}

	// teleport the CameraRig so that the Player xz position matches the Point xz position
	private void TeleportToPoint(Transform Point) {
		Debug.Log("Teleporting to point: " + Point.position);
		Vector3 pos = Point.position + (PlayerRig.position - Player.position);
		pos.y = Point.position.y;
		PlayerRig.position = pos;
		PlayerRig.rotation = Point.rotation;
	}

	public void TeleportToSpawnPoint() {
		TeleportToPoint(spawnPoint);
	}

	private void OnDamageReceived(float damage) {
		healthClock.UpdateScale();
	}

	float hostnumber = 0f;
	public void NewHost(float hostnum) {
		if (hostnum == 0f) {
			// get a random host number
			hostnumber = Random.Range(1f, 10000f);
			Sync.Send("HostNumber", hostnumber);
			// assume you are the host until someone tells you otherwise
			Global.isHost = true;
		}
		if (hostnum > hostnumber) {
			// someone else has a higher host number, so they are the host
			Global.isHost = false;
		} else if (hostnum == hostnumber) {
			// tie, generate a new host number
			hostnumber += Random.Range(1f, 10000f);
			Sync.Send("HostNumber", hostnumber);
		}
		
	}

	public void UnregisterHostListeners() {
		Sync.Unregister("WhoIsHost", (System.Action<int>)WhoIsHost);
		Sync.Unregister("NewHost", (System.Action<float>)NewHost);
		// unregister everything
		// Sync.Reset();
	}

	public void Die() {
		UnregisterHostListeners();
		Global.message = "You died!";
		// if I'm the host, tell all other clients that they are now the host
		if (Global.isHost) {
			Sync.Send("NewHost", 0);
		}
		Global.isHost = false;
		// destroy my player representation
		if (Global.myPlayerRepresentation != null) {
			Destroy(Global.myPlayerRepresentation.gameObject);
		}
		// go to scene 0 in 3 seconds
		Invoke(nameof(LoadSceneZero), 3f);
	}

	private void LoadSceneZero() {
		UnityEngine.SceneManagement.SceneManager.LoadScene(0);
	}
}
