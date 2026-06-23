using UnityEngine;

namespace CrazyPawn
{
    [CreateAssetMenu(menuName = "CrazyPawn/Extra Settings", fileName = "CrazyPawnExtraSettings")]
    public class CrazyPawnExtraSettings : ScriptableObject
    {
        [Header("Соединения")]
        [Tooltip("Материал линии соединения (unlit, белый, непрозрачный).")]
        [SerializeField] private Material _connectionLineMaterial;

        [Tooltip("Ширина линии соединения в юнитах.")]
        [SerializeField] private float _connectionLineWidth = 0.07f;

        [Header("Ввод")]
        [Tooltip("Порог в пикселях, отделяющий клик от драга при создании соединений.")]
        [SerializeField] private float _dragThresholdPixels = 6f;

        [Header("Доска")]
        [Tooltip("Размер стороны клетки доски в юнитах.")]
        [SerializeField] private float _cellSize = 1.5f;

        [Tooltip("Материал для отрисовки шахматной доски (unlit).")]
        [SerializeField] private Material _boardMaterial;

        public Material ConnectionLineMaterial => _connectionLineMaterial;
        public float ConnectionLineWidth => _connectionLineWidth;
        public float DragThresholdPixels => _dragThresholdPixels;
        public float CellSize => _cellSize;
        public Material BoardMaterial => _boardMaterial;
    }
}
