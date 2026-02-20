using HCIKonstanz.Colibri.Synchronization;
using Oculus.Interaction.Input;
using UnityEngine;

[RequireComponent(typeof(SyncTransform))]
public class KnightHand : MonoBehaviour {
	[Tooltip("L or R")]
	public char hand = 'L';
	// 0: open, 1: close
	public int state = 0;

	public bool isOwner = false;
	ControllerInput controllerInput;

	public GameObject state0;
	public GameObject state1;

	SyncTransform syncTransform;
	string syncId;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        syncTransform = GetComponent<SyncTransform>();
		syncId = syncTransform.Id;
		syncId = syncId.Substring(10) + "KnightHand";
		Sync.Receive(syncId, (int newState) => {
			SetState(newState);
		});
		SetState(state);
    }

	void SetState(int newState) {
		state = newState;
		if (state == 0) {
			state0.SetActive(true);
			state1.SetActive(false);
		} else {
			state0.SetActive(false);
			state1.SetActive(true);
		}
	}

    // Update is called once per frame
    void Update() {
        if (!isOwner) return;
		if (controllerInput == null) {
			controllerInput = Global.controllerInput;
			return;
		}
		if (hand == 'L') {
			if (controllerInput.leftGrip || controllerInput.leftTrigger) {
				if (state != 1) {
					SetState(1);
					Sync.Send(syncId, 1);
				}
			} else {
				if (state != 0) {
					SetState(0);
					Sync.Send(syncId, 0);
				}
			}
		} else {
			if (controllerInput.rightGrip || controllerInput.rightTrigger) {
				if (state != 1) {
					SetState(1);
					Sync.Send(syncId, 1);
				}
			} else {
				if (state != 0) {
					SetState(0);
					Sync.Send(syncId, 0);
				}
			}
		}
	}
}
