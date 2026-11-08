using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using static Player1ElementSwitch;

public class Player1Shooting : NetworkBehaviour
{
    public BulletData[] elementBulletsData;
    public Transform shootingPoint;
    public float shootingCooldown;
    public Rigidbody playerRigidBody;

    private void Start()
    {
        playerRigidBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!IsOwner) return;

        if (elementBulletsData.Length == 0 || elementBulletsData[((int)player1CurrentElement)] == null) return;

        ShootingCooldown();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && shootingCooldown <= 0)
        {
            ShootCurrentElement();
            shootingCooldown = elementBulletsData[(int)player1CurrentElement].shootingRate;
        }
    }
    void ShootingCooldown()
    {
        if (shootingCooldown > 0)
        {
            shootingCooldown -= Time.deltaTime;
            shootingCooldown = Mathf.Clamp(shootingCooldown, 0f, elementBulletsData[(int)player1CurrentElement].shootingRate);
        }
    }

    void ShootCurrentElement()
    {

        BulletData activeData = elementBulletsData[((int)player1CurrentElement)];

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
