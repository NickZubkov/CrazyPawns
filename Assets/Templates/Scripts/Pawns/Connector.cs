using UnityEngine;

namespace CrazyPawn
{
    public class Connector : MonoBehaviour
    {
        [SerializeField] private Pawn _owner;
        [SerializeField] private Renderer _renderer;

        private Material _baseMaterial;
        private Material _connectionHighlight;
        private Material _deleteHighlight;

        public Pawn Owner => _owner;
        public Vector3 Position => transform.position;

        private void Awake()
        {
            _baseMaterial = _renderer.sharedMaterial;
        }

        public void SetConnectionHighlight(Material material)
        {
            _connectionHighlight = material;
            Apply();
        }

        public void ClearConnectionHighlight()
        {
            _connectionHighlight = null;
            Apply();
        }

        public void SetDeleteHighlight(Material material)
        {
            _deleteHighlight = material;
            Apply();
        }

        public void ClearDeleteHighlight()
        {
            _deleteHighlight = null;
            Apply();
        }

        private void Apply()
        {
            if (_deleteHighlight != null)
            {
                _renderer.sharedMaterial = _deleteHighlight;
            }
            else if (_connectionHighlight != null)
            {
                _renderer.sharedMaterial = _connectionHighlight;
            }
            else
            {
                _renderer.sharedMaterial = _baseMaterial;
            }
        }
    }
}
