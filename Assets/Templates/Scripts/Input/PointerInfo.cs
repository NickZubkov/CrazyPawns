using UnityEngine;

namespace CrazyPawn
{
    public struct PointerInfo
    {
        public Vector2 ScreenPosition;
        public HitKind Kind;
        public Pawn Pawn;
        public Connector Connector;
        public Vector3 GroundPoint;
    }
}
