/* do not use: it does not work properly yet */
using System;
using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;

public class ChangePhysicsAuthority : MonoBehaviour {
	public GameManager gm;
	private GameObject ball;
	private Rigidbody ballRB;
	private SyncTransform ballST;

	void Start() {
		Sync.Receive("GetVelocity", (Action<Vector3>)GetVelocity);
	} 
	void OnTriggerEnter(Collider other) {
		if (gm == null) return;
		ball = other.gameObject;
		ballRB = ball.GetComponent<Rigidbody>();
		ballST = ball.GetComponent<SyncTransform>();

		if (gm.isBaller && ballST && ballRB) {
			//ballST.UseLocalTransform = false;
			ballRB.useGravity = false;
			//ballST.PhysicsAuthority = false;
			Sync.Send("GetVelocity", ballRB.linearVelocity);
		}
	}

	void GetVelocity(Vector3 velocity) {
		if (gm.isBaller) return;
		if (ballRB) {
			
			if (ballST) {
				ballST.PhysicsAuthority = true;
				//ballST.UseLocalTransform = true;
			}
			ballRB.useGravity = true;
			ballRB.linearVelocity = velocity;
		}

	}
}
