using HCIKonstanz.Colibri.Synchronization;
using TMPro;
using UnityEngine;
using System;

public class ScoreBoard : MonoBehaviour
{
    public int P1Score;
	public int P2Score;

	public TextMeshPro p1ScoreText;
	public TextMeshPro p2ScoreText;

	void Start() {
		Sync.Receive("SyncScores", (Action<int>)SyncScores);
	}

	public void add_score(int playerID) {
		if (playerID == 1) {
			P1Score += 1;
			p1ScoreText.text = P1Score.ToString();
		} else if (playerID == 2) {
			P2Score += 1;
			p2ScoreText.text = P2Score.ToString();
		}
		// bithack because we want to make a new Syncable struct
		int scores = (P1Score << 16) | (P2Score & 0xFFFF);
		Sync.Send("SyncScores", scores);
	}

	void SyncScores(int scores) {
		int p1Score = (int)(scores >> 16);
		int p2Score = (int)(scores & 0xFFFF);
		P1Score = p1Score;
		P2Score = p2Score;
		p1ScoreText.text = P1Score.ToString();
		p2ScoreText.text = P2Score.ToString();
	}
}
