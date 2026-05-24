using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public Text player1ScoreText;
    public Text player2ScoreText;
    public Text currentBreakText;
    private int player1Score = 0;
    private int player2Score = 0;
    private int currentBreak = 0;

    void Awake() { Instance = this; }

    public void AddPoints(int points) {
        currentBreak += points;
        currentBreakText.text = "Break: " + currentBreak;
        if (GameManager.Instance.currentState == GameManager.GameState.Player1Turn) {
            player1Score += points;
            player1ScoreText.text = "Player 1: " + player1Score;
        } else {
            player2Score += points;
            player2ScoreText.text = "Player 2: " + player2Score;
        }
    }

    public void EndBreak() {
        currentBreak = 0;
        currentBreakText.text = "Break: 0";
    }
}
