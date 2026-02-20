using System.Collections.Generic;
using HCIKonstanz.Colibri.Synchronization;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using System;
using Newtonsoft.Json.Linq;

public enum SkeletonState {
	None,
	Idle,
	Chasing,
	Attacking,
	Hurt,
};

[Serializable]
public struct AnimationChage {
	public string id;
	public string animation;
	public float crossfade;
}

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(SyncTransform))]
public class Skeleton : MonoBehaviour {
	[Header("References")]
	public GameObject HurtsoundPrefab;
	public GameObject slashSoundPrefab;
	public GameObject DamageArea;

	[Header("Debug")]
	
    public List<Transform> targets;

	public Transform target;

	[Header("Settings")]

	public float walkingSpeed = 0.5f;
	public float runningSpeed = 2.5f;

	public float detactionRange = 2.8f;

	public SkeletonState currentState = SkeletonState.Idle;

	public Healthbar healthbar;

	public float minimalAttackDistance = 2.5f;
    NavMeshAgent agent;
    Animator animator;
	SyncTransform syncTransform;
	
	public string currentAnimation = "Realive";
    public float distanceToTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
		syncTransform = GetComponent<SyncTransform>();
		targets = new List<Transform>();
		// sync animations over network
		Sync.Receive("FadeToAnimation", (Action<JToken>)FadeAnimationListener);
		ChangeAnimation("Realive", 0.1f);
		GetTarget();
    }

	bool isInitialized = false;
	void HostInit() {
		if (isInitialized) return;
		if (!Global.isHost) return;
		//syncTransform.PhysicsAuthority = true;
		agent.enabled = true;
		isInitialized = true;
	}

	public void GetTargetList() {
		if (Global.gameManager == null) return;
		
		// Clean up null players first (iterate backwards to safely remove)
		for (int i = Global.gameManager.Players.Count - 1; i >= 0; i--) {
			if (Global.gameManager.Players[i] == null) {
				Global.gameManager.Players.RemoveAt(i);
			}
		}
		
		// Build targets list from valid players
		targets = new List<Transform>();
		foreach (var player in Global.gameManager.Players) {
			targets.Add(player.transform);
		}
	}

	public void Hurt(float damage) {
		float damagethreshold = 30.0f;
		if (healthbar != null) damagethreshold = 0.5f * healthbar.currentHealth;
		
		if (damage > damagethreshold) {
			if(HurtsoundPrefab != null) Instantiate(HurtsoundPrefab, transform.position, quaternion.identity);
			ChangeAnimation("Hurt", 0.1f, 0f, SkeletonState.Idle);
			currentState = SkeletonState.Hurt;
		}
	}

	Vector3 patrolPoint = Vector3.zero;
	float patrolPointTimer = 0.0f;
	const float patrolPointTime = 5.0f;

	void FindPatrolPoint() {
		if (patrolPointTimer > 0.0f) {
			patrolPointTimer -= Time.deltaTime;
			return;
		} else {
			patrolPointTimer = patrolPointTime;
		}
		const float patrolRadius = 5.0f;
		const int maxAttempts = 10;
		
		// Try multiple times to find a valid point on the NavMesh
		for (int i = 0; i < maxAttempts; i++) {
			float x = UnityEngine.Random.Range(-patrolRadius, patrolRadius);
			float z = UnityEngine.Random.Range(-patrolRadius, patrolRadius);
			Vector3 randomPoint = new Vector3(transform.position.x + x, transform.position.y, transform.position.z + z);
			
			// Sample the NavMesh to get a valid point on the terrain
			NavMeshHit hit;
			if (NavMesh.SamplePosition(randomPoint, out hit, patrolRadius, NavMesh.AllAreas)) {
				patrolPoint = hit.position;
				return; // Successfully found a point on the mesh
			}
		}
		
		// If no valid point found after all attempts, keep the current patrol point
		// Don't change it to an invalid location
	}

    // Update is called once per frame
    void Update() {
		// only the host controls AI
		if (Global.isHost != true) return;
		HostInit();
		
		if (SkeletonState.Attacking != currentState) {
			DamageArea.SetActive(false);
		}

		if (SkeletonState.Chasing != currentState) {
			// reset animator speed
			animator.speed = 1.0f;
		}

		switch (currentState) {
			case SkeletonState.None:
				Debug.LogError("Skeleton in None state");
				currentState = SkeletonState.Idle;
				break;
			case SkeletonState.Idle:
				UpdateIdle();
				break;
			case SkeletonState.Chasing:
				UpdateChasing();
				break;
			case SkeletonState.Attacking:
				break;
			case SkeletonState.Hurt:
				break;
		}
	}

	void UpdateIdle() {
		GetTarget();
		// await the Realive animation to finish
		if (currentAnimation == "Realive") return;
		agent.speed = walkingSpeed;
		FindPatrolPoint();
		if (patrolPoint != Vector3.zero) agent.SetDestination(patrolPoint);
		// get the current velocity
		Vector3 velocity = agent.velocity;
		// check if the velocity is almost at the speed of the agent
		if (velocity.magnitude > 0.03f) {
			ChangeAnimation("Walk", 0.2f);
		} else {
			ChangeAnimation("Idle");
		}

		
		if (target == null) return;
        // if a target is found, start chasing
		currentState = SkeletonState.Chasing;
		agent.speed = runningSpeed;
		agent.SetDestination(target.position);
		
	}

	public float debugDistanceToTarget;

	void UpdateChasing() {
		if (target == null) {
			currentState = SkeletonState.Idle;
			return;
		}
		agent.SetDestination(target.position);
		// get the current velocity
		Vector3 velocity = agent.velocity;
		// check if the velocity is almost at the speed of the agent
		if (velocity.magnitude < walkingSpeed) {
			ChangeAnimation("Walk", 0.2f);
		} else {
			ChangeAnimation("Run", 0.2f);
		}
		// update the animation speed based on the agent speed
		animator.speed = velocity.magnitude / agent.speed;
		// check if we are close enough to attack
		debugDistanceToTarget = (target.position - transform.position).magnitude;
        if ((target.position - transform.position).magnitude < minimalAttackDistance) {
			Attack();
		}
	}



	void Attack() {
		Debug.Log("Skeleton Attack");
		DamageArea.SetActive(true);
		currentState = SkeletonState.Attacking;
		// initiate attack sound
		if(slashSoundPrefab != null) Instantiate(slashSoundPrefab, transform.position, quaternion.identity);
		// reset the agent
		agent.ResetPath();
		// get a random number in [3]
		int attackAnim = UnityEngine.Random.Range(0, 3);
		switch (attackAnim) {
			case 0:
				ChangeAnimation("Attack 1", 0.1f);
				break;
			case 1:
				ChangeAnimation("Attack 2", 0.1f);
				break;
			case 2:
				ChangeAnimation("Attack 3", 0.1f);
				break;
		}
	}

	// Search for target every few seconds because it is expensive
	const float targetUpdateTime = 1.0f;
	float targetUpdateTimer = 0.0f;

	void GetTarget() {
		targetUpdateTimer += Time.deltaTime;
		if (targetUpdateTimer < targetUpdateTime) return;
		targetUpdateTimer = 0.0f;
		GetTargetList();
		// if the target list is empty, return
		if (targets.Count == 0) {
			
			targetUpdateTimer = targetUpdateTime;
			return;
		}
		float closestDistance = float.MaxValue;
		Transform closestTarget = null;
		foreach (Transform t in targets) {
			if (t == null) continue;
			float dist = (t.position - transform.position).sqrMagnitude;
			// prefer targets that alling best with the forward direction of the skeleton
			if (dist > detactionRange * detactionRange) continue;
			Vector3 directionToTarget = (t.position - transform.position).normalized;
			float alignment = Vector3.Dot(transform.forward, directionToTarget);
			dist /= (alignment + Global.ε); // reduce distance for better aligned targets
			if (alignment < 0.1f) continue; // ignore targets that are behind the skeleton
			if (dist > detactionRange * detactionRange) continue;
			if (dist < closestDistance) {
				closestDistance = dist;
				closestTarget = t;
			}
		}
		target = closestTarget;
	}

   /*  private void OnAnimatorMove() {
        if(animator.GetBool("close")) {agent.speed=(animator.deltaPosition/Time.deltaTime).magnitude; }  
    } */


	public void ChangeAnimation(string animation, float crossfade = 0.2f, float delay = 0.0f, SkeletonState newState = SkeletonState.None) {

		if (delay > 0) StartCoroutine(Wait());
		else Validate();

		System.Collections.IEnumerator Wait() {
			if (delay > 10f) delay = 2f;
			Debug.Log("Waiting for " + delay + " seconds to change animation to " + animation);
			yield return new WaitForSeconds(delay - crossfade);
			Debug.Log("Finished waiting, changing animation to " + animation);
			Validate();
		}

		void Validate() {
			if (currentAnimation == animation) return;
			if (newState != SkeletonState.None) currentState = newState;
			if (animation == "") {
				currentState = SkeletonState.Idle;
				currentAnimation = "Idle";
			} else {
				currentAnimation = animation;
			}
			animator.CrossFade(currentAnimation, crossfade);
			if (Global.isHost != true) return;
			AnimationChage ac = new AnimationChage();
			ac.id = syncTransform.Id;
			ac.animation = currentAnimation;
			ac.crossfade = crossfade;
			// send the animation change to other clients
			Sync.Send("FadeToAnimation", JToken.FromObject(ac));
		}
		
	}


	void FadeAnimationListener(JToken token) {
		AnimationChage Anim = token.ToObject<AnimationChage>();
		if (syncTransform.Id != Anim.id) return;
		currentAnimation = Anim.animation;
		animator.CrossFade(currentAnimation, Anim.crossfade);
	}

	void OnDestroy() {
		Sync.Unregister("FadeToAnimation", (Action<JToken>)FadeAnimationListener);
	}


}
