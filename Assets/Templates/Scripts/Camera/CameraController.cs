using UniRx;
using UnityEngine;
using Zenject;

namespace CrazyPawn
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private float _zoomSpeed = 2f;
        [SerializeField] private float _minHeight = 2f;
        [SerializeField] private float _maxHeight = 50f;

        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        private IInputService _input;

        [Inject]
        public void Construct(IInputService input)
        {
            _input = input;
        }

        private void Start()
        {
            _input.PointerDown
                .Where(pointer => pointer.Kind == HitKind.None)
                .Subscribe(BeginPan)
                .AddTo(_disposables);

            _input.Scroll
                .Subscribe(Zoom)
                .AddTo(_disposables);
        }

        private void OnDestroy()
        {
            _disposables.Dispose();
        }

        private void BeginPan(PointerInfo down)
        {
            var grabPoint = down.GroundPoint;

            _input.PointerDrag
                .TakeUntil(_input.PointerUp)
                .Subscribe(drag => Pan(grabPoint, drag.GroundPoint));
        }

        private void Pan(Vector3 grabPoint, Vector3 currentPoint)
        {
            var delta = grabPoint - currentPoint;
            delta.y = 0f;
            transform.position += delta;
        }

        private void Zoom(float scroll)
        {
            var ground = _input.Sample().GroundPoint;
            var direction = (ground - transform.position).normalized;

            var target = transform.position + direction * (scroll * _zoomSpeed);
            target.y = Mathf.Clamp(target.y, _minHeight, _maxHeight);

            transform.position = target;
        }
    }
}
