using HCIKonstanz.Colibri.Synchronization;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(SyncTransform))]
public class SpawnLogs : MonoBehaviour
{
    public GameObject logPrefab;
	public GameObject soundEffect;
	public int numberOfLogs = 5;
	public Vector3 spawnAreaSize = new Vector3(.5f, 0, .5f);

/* 	string syncId;
	void DestroyListener(bool destroy) {
		if (destroy) {
			Sync.Unregister(syncId, DestroyListener);
			Destroy(gameObject);
			
		}
	} */

/* 	bool initialized = false;
	void Initialize() {
		if (initialized) return;
		if (!Global.isHost) return;
		initialized = true;
		GetComponent<SyncTransform>().PhysicsAuthority = true;
	}

	void Update() {
		Initialize();
	} */
	SyncTransform syncTransform;
	Hurt hurt;
	void Start() {
		syncTransform = GetComponent<SyncTransform>();
		hurt = GetComponent<Hurt>();
/* 		syncId = syncTransform.Id + "_destroy";
		syncId = syncId.Substring(8);
		Sync.Receive(syncId, DestroyListener); */
	}

	public void SpawnLogsOnObject() {
		if (!Global.isHost) return;
		syncTransform.PhysicsAuthority = true;
		Instantiate(soundEffect, transform.position, Quaternion.identity);
		for (int i = 0; i < numberOfLogs; i++)
		{
			Vector3 randomPosition = new Vector3(
				Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
				0,
				Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
			);
			GameObject log = Instantiate(logPrefab, transform.position + randomPosition, Quaternion.identity);
			log.GetComponent<SyncTransform>().PhysicsAuthority = true;
		}
		// destroy this object
		/* Sync.Send(syncId, true); */
		
		hurt.enabled = false;
		
		/* Sync.Unregister(syncId, DestroyListener); */
		Destroy(gameObject, 0.1f);
		gameObject.SetActive(false);
	}
}
