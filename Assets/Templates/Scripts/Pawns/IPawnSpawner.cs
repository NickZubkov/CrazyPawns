using UnityEngine;

namespace CrazyPawn
{
    public interface IPawnSpawner
    {
        public Pawn Spawn(Vector3 position);
    }
}
