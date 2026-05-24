using UnityEngine;
using UnityEngine.UI;

public class CueController : MonoBehaviour
{
    public Transform cueBall;
    public LineRenderer aimingLine;
    public Slider powerSlider;
    public float maxForce = 50f;
    private float currentForce;
    private float rotationSpeed = 100f;

    void Update() {
        if (GameManager.Instance.currentState == GameManager.GameState.BallsMoving) {
            aimingLine.enabled = false;
            return;
        }
        aimingLine.enabled = true;
        float rotateInput = Input.GetAxis("Horizontal");
        transform.RotateAround(cueBall.position, Vector3.up, rotateInput * rotationSpeed * Time.deltaTime);
        transform.position = cueBall.position - transform.forward * 2f;
        DrawAimingLine();

        if (Input.GetKeyDown(KeyCode.Space)) Shoot();
    }

    void DrawAimingLine() {
        aimingLine.SetPosition(0, cueBall.position);
        RaycastHit hit;
        if (Physics.Raycast(cueBall.position, transform.forward, out hit, 100f)) aimingLine.SetPosition(1, hit.point);
        else aimingLine.SetPosition(1, cueBall.position + transform.forward * 10f);
    }

    void Shoot() {
        currentForce = powerSlider.value * maxForce;
        Rigidbody rb = cueBall.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * currentForce, ForceMode.Impulse);
        GameManager.Instance.SetBallsMoving();
    }
}
