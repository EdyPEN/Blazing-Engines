using UnityEngine;

public static class BulletAiming
{
    public static Vector3 GetInterceptPoint(
        Vector3 origin,
        Vector3 targetPosition,
        Vector3 targetVelocity,
        float projectileSpeed,
        float maxFlightTime)
    {
        if (projectileSpeed <= Mathf.Epsilon || maxFlightTime <= 0f)
            return targetPosition;

        Vector3 relativePosition = targetPosition - origin;
        float a = targetVelocity.sqrMagnitude - projectileSpeed * projectileSpeed;
        float b = 2f * Vector3.Dot(relativePosition, targetVelocity);
        float c = relativePosition.sqrMagnitude;
        float interceptTime = float.PositiveInfinity;

        if (Mathf.Abs(a) < 0.0001f)
        {
            if (Mathf.Abs(b) > 0.0001f)
            {
                float time = -c / b;
                if (time > 0f)
                    interceptTime = time;
            }
        }
        else
        {
            float discriminant = b * b - 4f * a * c;

            if (discriminant >= 0f)
            {
                float squareRoot = Mathf.Sqrt(discriminant);
                float firstTime = (-b - squareRoot) / (2f * a);
                float secondTime = (-b + squareRoot) / (2f * a);

                if (firstTime > 0f)
                    interceptTime = firstTime;

                if (secondTime > 0f && secondTime < interceptTime)
                    interceptTime = secondTime;
            }
        }

        if (float.IsInfinity(interceptTime) || interceptTime > maxFlightTime)
            return targetPosition;

        return targetPosition + targetVelocity * interceptTime;
    }
}