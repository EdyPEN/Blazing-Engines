using UnityEngine;
using UnityEngine.InputSystem;
using static ElementsScript;

public class Player1Shooting : MonoBehaviour
{
    public BulletData[] elementBulletsData;
    public Elements currentElement;
    public Transform shootingPoint;
    public float shootingCooldown;
    public Rigidbody playerRigidBody;

    private void Start()
    {
        playerRigidBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        HandleElementSwitching();

        if (elementBulletsData.Length == 0 || elementBulletsData[((int)currentElement)] == null) return;

        ShootingCooldown();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && shootingCooldown <= 0)
        {
            ShootCurrentElement();
            shootingCooldown = elementBulletsData[(int)currentElement].shootingRate;
        }
    }
    void ShootingCooldown()
    {
        if (shootingCooldown > 0)
        {
            shootingCooldown -= Time.deltaTime;
            shootingCooldown = Mathf.Clamp(shootingCooldown, 0f, elementBulletsData[(int)currentElement].shootingRate);
        }
    }

    void HandleElementSwitching()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) currentElement = Elements.Fire;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) currentElement = Elements.Ice;
            if (Keyboard.current.digit3Key.wasPressedThisFrame) currentElement = Elements.Lightning;
            if (Keyboard.current.digit4Key.wasPressedThisFrame) currentElement = Elements.Chaos;
            if (Keyboard.current.digit5Key.wasPressedThisFrame) currentElement = Elements.Ground;
        }
    }

    void ShootCurrentElement()
    {

        BulletData activeData = elementBulletsData[((int)currentElement)];

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition);
        Vector3 targetPoint = Physics.Raycast(ray, out RaycastHit hit, 1000f) ? hit.point : ray.GetPoint(100f);

        GameObject bulletObj = Instantiate(activeData.bulletPrefab, shootingPoint.position, Quaternion.identity);

        Vector3 shootDirection = (targetPoint - shootingPoint.position).normalized;
        bulletObj.transform.rotation = Quaternion.LookRotation(shootDirection);

        if (bulletObj.TryGetComponent<BulletBehavior>(out BulletBehavior behavior))
        {
            behavior.Initialize(activeData, shootDirection);
        }
    }
}
