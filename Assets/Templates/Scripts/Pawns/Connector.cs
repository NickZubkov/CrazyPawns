using UnityEngine;

namespace CrazyPawn
{
    public class Connector : MonoBehaviour
    {
        [SerializeField] private Pawn _owner;
        [SerializeField] private Renderer _renderer;

        private Material _baseMaterial;

        public Pawn Owner => _owner;
        public Vector3 Position => transform.position;

        private void Awake()
        {
            _baseMaterial = _renderer.sharedMaterial;
        }

        public void SetMaterial(Material material)
        {
            _renderer.sharedMaterial = material;
        }

        public void RestoreMaterial()
        {
            _renderer.sharedMaterial = _baseMaterial;
        }
    }
}
