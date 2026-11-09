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

    [Range(0f, 5f)]
    public float traction;

    [SerializeField] float acceleration;
    [SerializeField] float deceleration;
    [SerializeField] float boostedDeceleration;
    [SerializeField] float naturalDeceleration;
    [SerializeField] float steeringRange;
    [SerializeField] float steerSpeed;

    [Header("Testing")]
    public bool testingReturn;

    float baseTraction;
    float slowFactor = 1f;
    bool paralyzed;
    bool controlsInverted;
    Coroutine slowRoutine;
    Coroutine tractionRoutine;
    Coroutine paralyzeRoutine;
    Coroutine invertRoutine;

    public bool ControlsInverted => controlsInverted;

    private void Start()
    {
        currentSpeed = minSpeed;
        baseTraction = traction;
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
        bool accelerating = accelerationInput && !paralyzed;
        bool decelerating = decelerationInput && !paralyzed;

        if (currentBoost == 0 && currentSpeed <= maxSpeed)
        {
            if (accelerating)
                currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
            else if (decelerating)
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

        Vector2 strafe = paralyzed ? Vector2.zero : strafeInput;
        if (controlsInverted) strafe.x = -strafe.x;

        float targetHorizontalMovement = strafe.x * steerSpeed;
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

        if ((transform.position.x <= minX && strafe.x < 0) || (transform.position.x >= maxX && strafe.x > 0))
        {
            horizontalMovement = 0f;
        }

        rb.linearVelocity = new Vector3(horizontalMovement, rb.linearVelocity.y, currentSpeed * slowFactor);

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

    public void ApplySlow(float amount, float duration)
    {
        if (slowRoutine != null) StopCoroutine(slowRoutine);
        slowRoutine = StartCoroutine(SlowRoutine(amount, duration));
    }

    IEnumerator SlowRoutine(float amount, float duration)
    {
        slowFactor = Mathf.Min(slowFactor, 1f - Mathf.Clamp01(amount));
        yield return new WaitForSeconds(duration);
        slowFactor = 1f;
        slowRoutine = null;
    }

    public void ApplyTractionLoss(float loss, float duration)
    {
        if (tractionRoutine != null) StopCoroutine(tractionRoutine);
        tractionRoutine = StartCoroutine(TractionRoutine(loss, duration));
    }

    IEnumerator TractionRoutine(float loss, float duration)
    {
        traction = Mathf.Min(traction, baseTraction * (1f - Mathf.Clamp01(loss)));
        yield return new WaitForSeconds(duration);
        traction = baseTraction;
        tractionRoutine = null;
    }

    public void Paralyze(float duration)
    {
        if (paralyzeRoutine != null) StopCoroutine(paralyzeRoutine);
        paralyzeRoutine = StartCoroutine(ParalyzeRoutine(duration));
    }

    IEnumerator ParalyzeRoutine(float duration)
    {
        paralyzed = true;
        yield return new WaitForSeconds(duration);
        paralyzed = false;
        paralyzeRoutine = null;
    }

    public void InvertControls(float duration)
    {
        if (invertRoutine != null) StopCoroutine(invertRoutine);
        invertRoutine = StartCoroutine(InvertRoutine(duration));
    }

    IEnumerator InvertRoutine(float duration)
    {
        controlsInverted = true;
        yield return new WaitForSeconds(duration);
        controlsInverted = false;
        invertRoutine = null;
    }

    void Testing()
    {
        if (transform.position.z > 200)
            transform.position = new Vector3(transform.position.x, transform.position.y, -200);
    }

    public Vector3 Velocity => rb != null ? rb.linearVelocity : Vector3.zero;
}
