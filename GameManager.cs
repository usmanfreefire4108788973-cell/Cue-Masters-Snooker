using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public enum GameState { Player1Turn, Player2Turn, BallsMoving, GameOver }
    public GameState currentState;
    [SerializeField] private Rigidbody[] allBalls;
    private bool waitingForBallsToStop = false;

    void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start() {
        currentState = GameState.Player1Turn;
    }

    void Update() {
        if (currentState == GameState.BallsMoving) CheckIfBallsStopped();
    }

    public void SwitchTurn() {
        if (currentState == GameState.Player1Turn) currentState = GameState.Player2Turn;
        else if (currentState == GameState.Player2Turn) currentState = GameState.Player1Turn;
    }

    private void CheckIfBallsStopped() {
        bool anyBallMoving = false;
        foreach (Rigidbody ball in allBalls) {
            if (ball.velocity.magnitude > 0.05f) { anyBallMoving = true; break; }
        }
        if (!anyBallMoving && waitingForBallsToStop) {
            waitingForBallsToStop = false;
            SwitchTurn();
        }
    }

    public void SetBallsMoving() {
        currentState = GameState.BallsMoving;
        waitingForBallsToStop = true;
    }
}
