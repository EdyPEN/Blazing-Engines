using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using static Player1ElementSwitch;
using static Player1Fuel;

public class Player1Shooting : NetworkBehaviour
{
    public BulletData[] elementBulletsData;
    public Transform shootingPoint;
    public float shootingCooldown;
    public AudioSource shootingAudioSource;
    public AudioClip shootingClip;

    void Update()
    {
        if (!IsHost) return;

        if (isDead.Value == true) return;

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
        if (shootingPoint == null || Camera.main == null || Mouse.current == null) return;

        BulletData activeData = elementBulletsData[(int)player1CurrentElement];
        if (activeData == null || activeData.bulletPrefab == null) return;

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition);
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            targetPoint = hit.point;

            HazardBase target = hit.collider.GetComponentInParent<HazardBase>();
            if (target != null)
            {
                targetPoint = BulletAiming.GetInterceptPoint(
                    shootingPoint.position,
                    hit.collider.bounds.center,
                    new Vector3(0, 0, target.AimVelocity.z),
                    activeData.speed,
                    activeData.lifespan);
            }
        }
        else
        {
            targetPoint = ray.GetPoint(100f);
        }

        Vector3 shootDirection = (targetPoint - shootingPoint.position).normalized;
        if (shootDirection.sqrMagnitude <= Mathf.Epsilon) return;

        //GameObject bulletObj = Instantiate(activeData.bulletPrefab, shootingPoint.position, Quaternion.identity);
        GameObject bulletObj = BulletPool.Spawn(activeData.bulletPrefab, shootingPoint.position, Quaternion.identity);
        bulletObj.transform.rotation = Quaternion.LookRotation(shootDirection);

        if (!bulletObj.TryGetComponent<NetworkObject>(out NetworkObject networkObject) ||
            !bulletObj.TryGetComponent<BulletBehavior>(out BulletBehavior behavior))
        {
            Debug.LogError("Player bullet prefab needs a root NetworkObject and BulletBehavior.", activeData.bulletPrefab);
            Destroy(bulletObj);
            return;
        }

        behavior.Initialize(activeData, shootDirection, BulletTeam.Player);
        networkObject.Spawn();

        shootingAudioSource.PlayOneShot(shootingClip);
    }
}
