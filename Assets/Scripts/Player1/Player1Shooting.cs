using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Shooting : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform shootingPoint;
    public float projectileCooldown;
    public LayerMask aimLayerMask;
    

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            ShootAtCursor();
        }
    }

    void ShootAtCursor()
    {
        if (projectilePrefab == null || shootingPoint == null || Camera.main == null)
            return;

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition);
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, aimLayerMask))
        {
            targetPoint = hit.point;
        }
        else
        {
            // If it doesn't hit anything, project a point straight out along the ray
            targetPoint = ray.GetPoint(100f);
        }

        GameObject projectile = Instantiate(projectilePrefab, shootingPoint.position, Quaternion.identity);

        Vector3 shootDirection = (targetPoint - shootingPoint.position).normalized;

        if (projectile.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            //rb.linearVelocity = shootDirection * projectileSpeed;
        }

        // Point the projectile toward the target
        projectile.transform.rotation = Quaternion.LookRotation(shootDirection);
    }
}
