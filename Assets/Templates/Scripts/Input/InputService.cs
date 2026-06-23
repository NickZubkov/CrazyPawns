using System;
using UniRx;
using UnityEngine;

namespace CrazyPawn
{
    public class InputService : IInputService
    {
        private readonly Camera _camera;
        private readonly IPawnRegistry _registry;
        private readonly Plane _groundPlane = new Plane(Vector3.up, 0f);

        private readonly IObservable<PointerInfo> _pointerDown;
        private readonly IObservable<PointerInfo> _pointerUp;
        private readonly IObservable<PointerInfo> _pointerDrag;
        private readonly IObservable<PointerInfo> _rightPointerDown;
        private readonly IObservable<float> _scroll;

        public IObservable<PointerInfo> PointerDown => _pointerDown;
        public IObservable<PointerInfo> PointerUp => _pointerUp;
        public IObservable<PointerInfo> PointerDrag => _pointerDrag;
        public IObservable<PointerInfo> RightPointerDown => _rightPointerDown;
        public IObservable<float> Scroll => _scroll;

        public InputService(Camera camera, IPawnRegistry registry)
        {
            _camera = camera;
            _registry = registry;

            _pointerDown = Observable.EveryUpdate()
                .Where(_ => Input.GetMouseButtonDown(0))
                .Select(_ => Sample())
                .Share();

            _pointerUp = Observable.EveryUpdate()
                .Where(_ => Input.GetMouseButtonUp(0))
                .Select(_ => Sample())
                .Share();

            _pointerDrag = Observable.EveryUpdate()
                .Where(_ => Input.GetMouseButton(0))
                .Select(_ => Sample())
                .Share();

            _rightPointerDown = Observable.EveryUpdate()
                .Where(_ => Input.GetMouseButtonDown(1))
                .Select(_ => Sample())
                .Share();

            _scroll = Observable.EveryUpdate()
                .Select(_ => Input.mouseScrollDelta.y)
                .Where(delta => Mathf.Abs(delta) > Mathf.Epsilon)
                .Share();
        }

        public PointerInfo Sample()
        {
            var screenPosition = Input.mousePosition;
            var ray = _camera.ScreenPointToRay(screenPosition);

            var info = new PointerInfo
            {
                ScreenPosition = screenPosition,
                Kind = HitKind.None
            };

            GeometryUtils.TryProjectToGround(ray, _groundPlane, out var groundPoint);
            info.GroundPoint = groundPoint;

            if (Physics.Raycast(ray, out var hit))
            {
                var hitObject = hit.collider.gameObject;
                if (_registry.TryGetConnector(hitObject, out var connector))
                {
                    info.Kind = HitKind.Connector;
                    info.Connector = connector;
                    info.Pawn = connector.Owner;
                }
                else if (_registry.TryGetBody(hitObject, out var pawn))
                {
                    info.Kind = HitKind.Body;
                    info.Pawn = pawn;
                }
            }

            return info;
        }
    }
}
