using HCIKonstanz.Colibri.Synchronization;
using Unity.VisualScripting;
using UnityEngine;

public class Offen : MonoBehaviour {
	public float level = 0;
	// burn rate in levels per second
	public float burnRate = 1f / 30f;
	public float accelerationRate = 0.1f;
	public bool isOnFire = false;
    public GameObject level1Pile;
	public GameObject level2Pile;
	public GameObject level3Pile;
	public GameObject level4Pile;
	public GameObject fireEffect;
	public GameObject smokeEffect;
	public Train train;

    void Start() {
        Global.ovenObject = gameObject;
		AddFuel(0);
		Sync.Receive("ActiveFire", (System.Action<bool>)(active => {
			SetActiveFire(active);
		}));
		Sync.Receive("SyncLevel", (System.Action<float>)(newLevel => {
			SyncLevel(newLevel);
		}));
    }

	public void AddFuel(float amount) {
		level += amount;
		if (level > 0) {
			level1Pile.SetActive(true);
		} else {
			level1Pile.SetActive(false);
		}
		if (level > 1) {
			level2Pile.SetActive(true);
		} else {
			level2Pile.SetActive(false);
		}
		if (level > 2) {
			level3Pile.SetActive(true);
		} else {
			level3Pile.SetActive(false);
		}
		if (level > 3) {
			level4Pile.SetActive(true);
		} else {
			level4Pile.SetActive(false);
		}
		if (level > 4) {
			level = 4;
		} else if (level <= 0) {
			level = 0;
			SetActiveFire(false);
		}
	}

	public void SyncLevel(float level) {
		if (level > 0) {
			level1Pile.SetActive(true);
		} else {
			level1Pile.SetActive(false);
		}
		if (level > 1) {
			level2Pile.SetActive(true);
		} else {
			level2Pile.SetActive(false);
		}
		if (level > 2) {
			level3Pile.SetActive(true);
		} else {
			level3Pile.SetActive(false);
		}
		if (level > 3) {
			level4Pile.SetActive(true);
		} else {
			level4Pile.SetActive(false);
		}
	}

	public void SetActiveFire(bool active) {
		if (Global.isHost == true) {
			Sync.Send("ActiveFire", active);
		}
		isOnFire = active;
		fireEffect.SetActive(active);
		smokeEffect.SetActive(active);
	}

	// Sync time level every 10 seconds
	float syncTime = 10f;
	float syncTimer = 0f;

    // Update is called once per frame
    void Update() {
		if (Global.isHost != true) return;
		if (isOnFire) {
			if (train.trainState == TrainState.Stopped) {
				SetActiveFire(false);
				return;
			}
			AddFuel(-burnRate * Time.deltaTime);
			train.acceleration = accelerationRate * level;
		}
		syncTimer += Time.deltaTime;
		if (syncTimer >= syncTime) {
			syncTimer = 0f;
			Sync.Send("SyncLevel", level);
		}
	}

}
