using Unity.Netcode;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Movement : NetworkBehaviour
{
    private bool accelerationInput;
    private bool decelerationInput;
    private Vector2 strafeInput;

    [SerializeField] Rigidbody rb;

    public float maxSpeed;
    public float maxBoostedSpeed;
    public float minSpeed;
    public float currentSpeed;
    public float roadOffset;

    private float currentBoost;

    [Range (0f, 5f)]
    public float traction;

    [SerializeField] float acceleration;
    [SerializeField] float deceleration;
    [SerializeField] float boostedDeceleration;
    [SerializeField] float naturalDeceleration;
    [SerializeField] float steeringRange;
    [SerializeField] float steerSpeed;

    [Header("Testing")]
    public bool testingReturn;

    private void Start()
    {
        currentSpeed = minSpeed;
    }


    void Update()
    {
        if (!IsOwner) return;
        Acceleration();

        MoveCar();

        if (testingReturn)
            Testing();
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

    void Acceleration()
    {
        if (currentBoost == 0 && currentSpeed <= maxSpeed)
        {
            if (accelerationInput)
                currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
            else if (decelerationInput)
                currentSpeed = Mathf.MoveTowards(currentSpeed, minSpeed, deceleration * Time.deltaTime);
            else
                currentSpeed = Mathf.MoveTowards(currentSpeed, minSpeed, naturalDeceleration * Time.deltaTime);

            currentSpeed = Mathf.Clamp(currentSpeed, minSpeed, maxSpeed);
        }
        else if (currentBoost == 0)
            currentSpeed = Mathf.MoveTowards(currentSpeed, minSpeed, boostedDeceleration * Time.deltaTime);
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxBoostedSpeed, currentBoost * Time.deltaTime);
            currentSpeed = Mathf.Clamp(currentSpeed, minSpeed, maxBoostedSpeed);
        }

    }

    void MoveCar()
    {
        float minX = roadOffset - steeringRange;
        float maxX = roadOffset + steeringRange;

        float targetHorizontalMovement = strafeInput.x * steerSpeed;
        float horizontalMovement;

        if (traction > 0f)
        {
            float effectiveTraction = traction * traction;
            horizontalMovement = Mathf.MoveTowards(rb.linearVelocity.x, targetHorizontalMovement, steerSpeed * effectiveTraction * Time.deltaTime);
        }
        else
        {
            horizontalMovement = rb.linearVelocity.x;
        }

        if ((transform.position.x <= minX && strafeInput.x < 0) || (transform.position.x >= maxX && strafeInput.x > 0))
        {
            horizontalMovement = 0f;
        }

        rb.linearVelocity = new Vector3(horizontalMovement, rb.linearVelocity.y, currentSpeed);

        if (transform.position.x < minX || transform.position.x > maxX)
        {
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, minX, maxX), transform.position.y, transform.position.z);
        }
    }

    public void Boosting(float boostDuration, float boostStrength)
    {
        StartCoroutine(BoostRoutine(boostDuration, boostStrength));
    }

    public IEnumerator BoostRoutine(float boostDuration, float boostStrength)
    {
        currentBoost = boostStrength;

        yield return new WaitForSeconds(boostDuration);

        currentBoost = 0;
    }

    void Testing()
    {
        if (transform.position.z > 200)
            transform.position = new Vector3(transform.position.x, transform.position.y, -200);
    }

    public Vector3 Velocity => rb != null ? rb.linearVelocity : Vector3.zero;
}
