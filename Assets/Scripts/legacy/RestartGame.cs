using UnityEngine;

public class RestartGame : MonoBehaviour {

	public GameManager gameManager;

	public GameObject GamePrefab;
	public Transform spawnPoint;
	private GameObject CurrentGameInstance;
	private AudioSource audioSource;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	private Selectable selectable;
	void Start() {
		audioSource = GetComponent<AudioSource>();
		selectable = GetComponent<Selectable>();
		// spawn the game
		CurrentGameInstance = Instantiate(GamePrefab, spawnPoint.position, spawnPoint.rotation);
		AddGameManagerToInstance();
	}
	public void Restart() {
		// play sound
		if (audioSource != null) {
			audioSource.Play();
		}
		// destroy current game instance
		if (CurrentGameInstance != null) {
			Destroy(CurrentGameInstance);
		}
		// spawn a new game instance
		CurrentGameInstance = Instantiate(GamePrefab, spawnPoint.position, spawnPoint.rotation);
		AddGameManagerToInstance();
		selectable.Neutralize();
	}

	public void AddGameManagerToInstance() {
		// for all objects in the game instance, set the game manager
		foreach (Transform child in CurrentGameInstance.transform) {
			Throwable th = child.GetComponent<Throwable>();
			if (th != null) {
				th.gm = gameManager;
			}
		}
	}
}
