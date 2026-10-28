using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Shooting : MonoBehaviour
{
    public BulletData[] elementBulletsData;
    public int currentElementIndex = 0;
    public Transform shootingPoint;
    public float shootingCooldown;

    void Update()
    {
        HandleElementSwitching();

        if (elementBulletsData.Length == 0 || elementBulletsData[currentElementIndex] == null) return;

        ShootingCooldown();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && shootingCooldown <= 0)
        {
            ShootCurrentElement();
            shootingCooldown = elementBulletsData[currentElementIndex].shootingRate;
        }
    }
    void ShootingCooldown()
    {
        if (shootingCooldown > 0)
        {
            shootingCooldown -= Time.deltaTime;
            shootingCooldown = Mathf.Clamp(shootingCooldown, 0f, elementBulletsData[currentElementIndex].shootingRate);
        }
    }

    void HandleElementSwitching()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) currentElementIndex = 0;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) currentElementIndex = 1;
            if (Keyboard.current.digit3Key.wasPressedThisFrame) currentElementIndex = 2;
            if (Keyboard.current.digit4Key.wasPressedThisFrame) currentElementIndex = 3;
            if (Keyboard.current.digit5Key.wasPressedThisFrame) currentElementIndex = 4;
        }

        currentElementIndex = Mathf.Clamp(currentElementIndex, 0, elementBulletsData.Length - 1);
    }

    void ShootCurrentElement()
    {

        BulletData activeData = elementBulletsData[currentElementIndex];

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
