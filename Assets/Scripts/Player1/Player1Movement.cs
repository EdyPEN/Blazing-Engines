using Unity.Netcode;
using Unity.Netcode.Components;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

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
    [SerializeField] float slowTransitionSpeed = 1f;

    [Header("Testing")]
    public bool testingReturn;

    float baseTraction;
    float slowFactor = 1f;
    float targetSlowFactor = 1f;
    bool paralyzed;
    bool controlsInverted;
    Coroutine slowRoutine;
    Coroutine tractionRoutine;
    Coroutine paralyzeRoutine;
    Coroutine invertRoutine;
    Coroutine blinkRoutine;

    public bool ControlsInverted => controlsInverted;

    private float baseSpeed;
    private float lastGroundedHeight;
    //public bool isFalling;
    [SerializeField] private bool falling;

    public bool isFalling
    {
        get => falling;
        set
        {
            falling = value;
            IgnoreTerrain(value);
        }
    }

    public float respawnBlinkDuration = 1f;
    public float respawnBlinkInterval = 0.1f;
    [SerializeField] private float respawnHeight;

    private void Start()
    {
        IgnoreTerrain(false);
        baseSpeed = minSpeed;
        currentSpeed = minSpeed;
        baseTraction = traction;
        lastGroundedHeight = transform.position.y;
    }


    void Update()
    {
        if (!IsOwner) return;

        if (isFalling) return;

        Acceleration();

        if (testingReturn)
            Testing();
    }

    private void FixedUpdate()
    {
        if (!IsOwner || rb == null) return;

        if (isFalling)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        Acceleration();

        MoveCar();

        if (Mathf.Abs(rb.linearVelocity.y) < 0.1f)
            lastGroundedHeight = rb.position.y;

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

        if (currentBoost == 0 && baseSpeed <= maxSpeed)
        {
            if (accelerating)
                baseSpeed = Mathf.MoveTowards(baseSpeed, maxSpeed, acceleration * Time.deltaTime);
            else if (decelerating)
                baseSpeed = Mathf.MoveTowards(baseSpeed, minSpeed, deceleration * Time.deltaTime);
            else
                baseSpeed = Mathf.MoveTowards(baseSpeed, minSpeed, naturalDeceleration * Time.deltaTime);

            baseSpeed = Mathf.Clamp(baseSpeed, minSpeed, maxSpeed);
        }
        else if (currentBoost == 0)
        {
            baseSpeed = Mathf.MoveTowards(baseSpeed, minSpeed, boostedDeceleration * Time.deltaTime);
        }
        else
        {
            baseSpeed = Mathf.MoveTowards(baseSpeed, maxBoostedSpeed, currentBoost * Time.deltaTime);
            baseSpeed = Mathf.Clamp(baseSpeed, minSpeed, maxBoostedSpeed);
        }

        slowFactor = Mathf.MoveTowards(
            slowFactor,
            targetSlowFactor,
            slowTransitionSpeed * Time.deltaTime);

        currentSpeed = baseSpeed * slowFactor;
    }

    void MoveCar()
    {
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

        if ((transform.position.x <= -steeringRange && strafe.x < 0) || (transform.position.x >= steeringRange && strafe.x > 0))
        {
            horizontalMovement = 0f;
        }

        rb.linearVelocity = new Vector3(horizontalMovement, rb.linearVelocity.y, currentSpeed);

        Vector3 position = rb.position;
        if (position.x < -steeringRange || position.x > steeringRange)
        {
            position.x = Mathf.Clamp(position.x, -steeringRange, steeringRange);
            rb.position = position;
        }
    }

    void IgnoreTerrain(bool ignore)
    {
        int layer = LayerMask.NameToLayer("Terrain");
        if (layer < 0) return;

        int terrainMask = 1 << layer;

        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            int excludeMask = c.excludeLayers.value;
            c.excludeLayers = ignore
                ? excludeMask | terrainMask
                : excludeMask & ~terrainMask;
        }
    }

    public void Respawn(Vector3 position, bool blink = true)
    {
        position.y = respawnHeight;
        isFalling = false;
        baseSpeed = minSpeed;
        currentSpeed = minSpeed;
        currentBoost = 0f;

        rb.linearVelocity = new Vector3(0f, 0f, minSpeed);

        NetworkTransform networkTransform = GetComponent<NetworkTransform>();
        if (networkTransform != null)
            networkTransform.Teleport(position, transform.rotation, transform.localScale);
        else
            transform.position = position;

        rb.position = position;

        if (blink)
            BlinkClientRpc();
    }

    [ClientRpc]
    void BlinkClientRpc()
    {
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = StartCoroutine(BlinkRoutine());
    }

    IEnumerator BlinkRoutine()
    {
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        float elapsed = 0f;
        bool visible = false;

        while (elapsed < respawnBlinkDuration)
        {
            foreach (MeshRenderer meshRenderer in renderers)
                meshRenderer.enabled = visible;

            visible = !visible;
            yield return new WaitForSeconds(respawnBlinkInterval);
            elapsed += respawnBlinkInterval;
        }

        bool dead = Player1Fuel.isDead.Value;
        foreach (MeshRenderer meshRenderer in renderers)
            meshRenderer.enabled = !dead;

        blinkRoutine = null;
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
        targetSlowFactor = Mathf.Min(slowFactor, 1f - Mathf.Clamp01(amount));

        while (!Mathf.Approximately(slowFactor, targetSlowFactor))
            yield return null;

        yield return new WaitForSeconds(duration);

        targetSlowFactor = 1f;
        slowRoutine = null;
    }

    public void ApplyTraction(float trapTraction, float duration)
    {
        if (tractionRoutine != null) StopCoroutine(tractionRoutine);
        tractionRoutine = StartCoroutine(TractionRoutine(trapTraction, duration));
    }

    IEnumerator TractionRoutine(float loss, float duration)
    {
        traction = Mathf.Min(baseTraction, Mathf.Clamp(loss, 0, 5));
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
        Vector3 position = rb.position;
        if (position.z > 200f)
        {
            position.z = -200f;
            rb.position = position;
        }
    }

    public Vector3 Velocity => rb != null ? rb.linearVelocity : Vector3.zero;
}
