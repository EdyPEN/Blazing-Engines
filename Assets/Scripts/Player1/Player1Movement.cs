using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Movement : MonoBehaviour
{
    private bool accelerationInput;
    private bool decelerationInput;
    private Vector2 strafeInput;

    [SerializeField] Rigidbody rb;

    public float maxSpeed;
    public float minSpeed;
    public float currentSpeed;
    public float roadOffset;

    [SerializeField] float acceleration;
    [SerializeField] float deceleration;
    [SerializeField] float steeringRange;
    [SerializeField] float steerSpeed;

    private void Start()
    {
        currentSpeed = minSpeed;
    }


    void Update()
    {
        HandleInput();
        MoveCar();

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

    void HandleInput()
    {
        // Acceeleration and deceleration
        if (accelerationInput)
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        else if (decelerationInput)
            currentSpeed = Mathf.MoveTowards(currentSpeed, minSpeed, deceleration * Time.deltaTime);
        else
            currentSpeed = Mathf.MoveTowards(currentSpeed, minSpeed, deceleration / 4 * Time.deltaTime);
    }

    void MoveCar()
    {
        float minX = roadOffset - steeringRange;
        float maxX = roadOffset + steeringRange;

        float horizontalMovement = strafeInput.x * steerSpeed;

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

    void Testing()
    {
        if (transform.position.z > 200)
            transform.position = new Vector3(transform.position.x, transform.position.y, -200);
    }
}
