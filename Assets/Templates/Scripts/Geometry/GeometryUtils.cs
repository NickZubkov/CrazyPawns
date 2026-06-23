using UnityEngine;

namespace CrazyPawn
{
    public static class GeometryUtils
    {
        public static Vector3 RandomPointInDisk(float radius)
        {
            var r = radius * Mathf.Sqrt(Random.value);
            var angle = Random.value * Mathf.PI * 2f;
            return new Vector3(r * Mathf.Cos(angle), 0f, r * Mathf.Sin(angle));
        }

        public static bool TryProjectToGround(Ray ray, Plane groundPlane, out Vector3 point)
        {
            if (groundPlane.Raycast(ray, out var enter))
            {
                point = ray.GetPoint(enter);
                return true;
            }

            point = Vector3.zero;
            return false;
        }

        public static bool PointInSquare(Vector3 point, float halfExtent)
        {
            return Mathf.Abs(point.x) <= halfExtent && Mathf.Abs(point.z) <= halfExtent;
        }
    }
}
