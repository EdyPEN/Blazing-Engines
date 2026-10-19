using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Shooting : MonoBehaviour
{
    public BulletData[] elementBullets;
    public int currentElementIndex = 0;
    public Transform shootingPoint;

    void Update()
    {
        // Example: Cycle through elements using scroll wheel or number keys 1-5
        HandleElementSwitching();

        // Check if player shoots
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            ShootCurrentElement();
        }
    }

    void HandleElementSwitching()
    {
        // Quick keyboard check for elements 1 through 5
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) currentElementIndex = 0;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) currentElementIndex = 1;
            if (Keyboard.current.digit3Key.wasPressedThisFrame) currentElementIndex = 2;
            if (Keyboard.current.digit4Key.wasPressedThisFrame) currentElementIndex = 3;
            if (Keyboard.current.digit5Key.wasPressedThisFrame) currentElementIndex = 4;
        }

        currentElementIndex = Mathf.Clamp(currentElementIndex, 0, elementBullets.Length - 1);
    }

    void ShootCurrentElement()
    {
        if (elementBullets.Length == 0 || elementBullets[currentElementIndex] == null) return;

        BulletData activeData = elementBullets[currentElementIndex];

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
