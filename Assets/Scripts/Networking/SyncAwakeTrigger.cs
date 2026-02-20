using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

public class SyncAwakeTrigger : MonoBehaviour
{
    [Header("References")]
	public GameObject toAwake;
	public string id = "1";
    void Start() {
        Sync.Receive("AwakeListener" + id, AwakeListener);
    }

	public void TriggerAwake() {
		Sync.Send("AwakeListener" + id, id);
		AwakeListener(id);
	}



	void AwakeListener(string receivedId) {
		if (receivedId != id) return;
		if (toAwake != null) {
			toAwake.SetActive(true);
		}
		Sync.Unregister("AwakeListener" + id, AwakeListener);
	}
}
