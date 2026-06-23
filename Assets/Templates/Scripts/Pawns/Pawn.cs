using System.Collections.Generic;
using UnityEngine;

namespace CrazyPawn
{
    public class Pawn : MonoBehaviour
    {
        [SerializeField] private Collider _bodyCollider;
        [SerializeField] private Renderer _bodyRenderer;
        [SerializeField] private Connector[] _connectors;

        private Material _baseMaterial;

        public Collider BodyCollider => _bodyCollider;
        public IReadOnlyList<Connector> Connectors => _connectors;

        public Vector3 Position
        {
            get => transform.position;
            set => transform.position = value;
        }

        private void Awake()
        {
            _baseMaterial = _bodyRenderer.sharedMaterial;
        }

        public void SetDeleteHighlight(bool active, Material deleteMaterial)
        {
            if (active)
            {
                _bodyRenderer.sharedMaterial = deleteMaterial;
                for (var i = 0; i < _connectors.Length; i++)
                {
                    _connectors[i].SetDeleteHighlight(deleteMaterial);
                }
            }
            else
            {
                _bodyRenderer.sharedMaterial = _baseMaterial;
                for (var i = 0; i < _connectors.Length; i++)
                {
                    _connectors[i].ClearDeleteHighlight();
                }
            }
        }
    }
}
