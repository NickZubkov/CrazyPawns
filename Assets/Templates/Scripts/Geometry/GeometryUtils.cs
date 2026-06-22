using UnityEngine;

namespace CrazyPawn
{
    public static class GeometryUtils
    {
        public static Vector3 RandomPointInDisk(float radius)
        {
            float r = radius * Mathf.Sqrt(Random.value);
            float angle = Random.value * Mathf.PI * 2f;
            return new Vector3(r * Mathf.Cos(angle), 0f, r * Mathf.Sin(angle));
        }
    }
}
