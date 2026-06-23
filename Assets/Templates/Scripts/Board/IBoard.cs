using UnityEngine;

namespace CrazyPawn
{
    public interface IBoard
    {
        public float HalfExtent { get; }
        public bool Contains(Vector3 worldPosition);
    }
}
