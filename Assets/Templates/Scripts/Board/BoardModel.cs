using UnityEngine;

namespace CrazyPawn
{
    public class BoardModel : IBoard
    {
        private readonly float _halfExtent;

        public float HalfExtent => _halfExtent;

        public BoardModel(CrazyPawnSettings settings, CrazyPawnExtraSettings extraSettings)
        {
            _halfExtent = settings.CheckerboardSize * extraSettings.CellSize * 0.5f;
        }

        public bool Contains(Vector3 worldPosition)
        {
            return GeometryUtils.PointInSquare(worldPosition, _halfExtent);
        }
    }
}
