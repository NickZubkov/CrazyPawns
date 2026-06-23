using System;
using UniRx;
using UnityEngine;
using Zenject;

namespace CrazyPawn
{
    public class PawnDragSystem : IInitializable, IDisposable
    {
        private readonly IInputService _input;
        private readonly IBoard _board;
        private readonly IPawnRegistry _registry;
        private readonly IConnectionService _connections;
        private readonly CrazyPawnSettings _settings;

        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public PawnDragSystem(IInputService input, IBoard board, IPawnRegistry registry, IConnectionService connections, CrazyPawnSettings settings)
        {
            _input = input;
            _board = board;
            _registry = registry;
            _connections = connections;
            _settings = settings;
        }

        public void Initialize()
        {
            _input.PointerDown
                .Where(pointer => pointer.Kind == HitKind.Body)
                .Subscribe(BeginDrag)
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }

        private void BeginDrag(PointerInfo down)
        {
            var pawn = down.Pawn;
            var offset = pawn.Position - down.GroundPoint;

            _input.PointerDrag
                .TakeUntil(_input.PointerUp)
                .Subscribe(
                    drag => MoveTo(pawn, drag.GroundPoint + offset),
                    () => EndDrag(pawn));
        }

        private void MoveTo(Pawn pawn, Vector3 target)
        {
            target.y = 0f;
            pawn.Position = target;
            pawn.SetDeleteHighlight(!_board.Contains(target), _settings.DeleteMaterial);
        }

        private void EndDrag(Pawn pawn)
        {
            if (_board.Contains(pawn.Position))
            {
                pawn.SetDeleteHighlight(false, _settings.DeleteMaterial);
                return;
            }

            _connections.RemovePawnConnections(pawn);
            _registry.Remove(pawn);
            UnityEngine.Object.Destroy(pawn.gameObject);
        }
    }
}
