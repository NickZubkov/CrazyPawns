using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace CrazyPawn
{
    public class ConnectionView : MonoBehaviour
    {
        private LineRenderer _line;
        private Connector _a;
        private Connector _b;

        [Inject]
        public void Construct(CrazyPawnExtraSettings settings)
        {
            _line = gameObject.AddComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _line.positionCount = 2;
            _line.sharedMaterial = settings.ConnectionLineMaterial;
            _line.widthMultiplier = settings.ConnectionLineWidth;
            _line.numCornerVertices = 0;
            _line.numCapVertices = 0;
            _line.alignment = LineAlignment.View;
            _line.shadowCastingMode = ShadowCastingMode.Off;
            _line.receiveShadows = false;
        }

        public void Bind(Connector first, Connector second)
        {
            _a = first;
            _b = second;
            UpdatePositions();
        }

        private void LateUpdate()
        {
            UpdatePositions();
        }

        private void UpdatePositions()
        {
            if (_a == null || _b == null)
            {
                return;
            }

            _line.SetPosition(0, _a.Position);
            _line.SetPosition(1, _b.Position);
        }
    }
}
