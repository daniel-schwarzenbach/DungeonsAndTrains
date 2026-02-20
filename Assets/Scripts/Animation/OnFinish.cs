using UnityEngine;

public class OnFinish : StateMachineBehaviour {
	public string animation;
	public SkeletonState nextState = SkeletonState.Idle;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		animator.GetComponent<Skeleton>().ChangeAnimation(animation, 0.2f, stateInfo.length);
	}
}
