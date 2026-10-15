using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class Player1Movement : MonoBehaviour
{
    private bool accelerationInput;
    private bool decelerationInput;
    private Vector2 strafeInput;

    public SplineContainer roadSpline;
    public float currentSpeed = 0f;
    public float maxSpeed = 20f;
    public float acceleration = 5f;
    public float deceleration = 8f;
    public float steeringRange = 3f;
    public float steerSpeed = 10f;

    private float splineProgress = 0f; // 0 to 1 along the road
    private float horizontalInput = 0f;

    void Update()
    {
        HandleInput();
        MoveCar();
    }

    public void OnAcceleration(InputAction.CallbackContext context)
    {
        accelerationInput = context.ReadValueAsButton();
    }

    public void OnDeceleration(InputAction.CallbackContext context)
    {
        decelerationInput = context.ReadValueAsButton();
    }

    public void OnStrafe(InputAction.CallbackContext context)
    {
        strafeInput = context.ReadValue<Vector2>();
    }

    void HandleInput()
    {
        // Acceeleration and deceleration
        if (accelerationInput)
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        if (decelerationInput)
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.deltaTime);

        // Horizontal movement
        horizontalInput = Mathf.Clamp(horizontalInput + strafeInput.x * steerSpeed * Time.deltaTime, -steeringRange, steeringRange);
    }

    void MoveCar()
    {
        if (roadSpline == null || maxSpeed <= 0) return;

        // Advance along the road spline based on speed
        float splineLength = roadSpline.CalculateLength();
        splineProgress += (currentSpeed * Time.deltaTime) / splineLength;
        splineProgress = Mathf.Repeat(splineProgress, 1f); // Loop track if needed

        // Get position and direction on the spline
        Vector3 pointOnSpline = roadSpline.EvaluatePosition(splineProgress);
        Vector3 forwardTangent = roadSpline.EvaluateTangent(splineProgress);

        // Align car rotation with the road curve
        Quaternion roadRotation = Quaternion.LookRotation(forwardTangent, Vector3.up);
        transform.rotation = roadRotation;

        // Apply local left/right offset so the player can steer across the road width
        Vector3 localOffset = transform.right * horizontalInput;
        transform.position = pointOnSpline + localOffset;
    }
}
