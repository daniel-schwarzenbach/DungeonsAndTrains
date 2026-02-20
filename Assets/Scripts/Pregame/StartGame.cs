using UnityEngine;

public class StartGame : MonoBehaviour {
    public PlayerType playerType = PlayerType.Knight;
	public void StartTheGame() {
		Global.playerType = playerType;
		UnityEngine.SceneManagement.SceneManager.LoadScene(1);
	}
}
