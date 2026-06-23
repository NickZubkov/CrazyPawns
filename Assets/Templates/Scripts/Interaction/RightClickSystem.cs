using System;
using UniRx;
using Zenject;

namespace CrazyPawn
{
    public class RightClickSystem : IInitializable, IDisposable
    {
        private readonly IInputService _input;
        private readonly IPawnSpawner _spawner;
        private readonly IConnectionService _connections;
        private readonly IBoard _board;

        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public RightClickSystem(IInputService input, IPawnSpawner spawner, IConnectionService connections, IBoard board)
        {
            _input = input;
            _spawner = spawner;
            _connections = connections;
            _board = board;
        }

        public void Initialize()
        {
            _input.RightPointerDown
                .Subscribe(OnRightClick)
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }

        private void OnRightClick(PointerInfo pointer)
        {
            if (pointer.Kind == HitKind.Connector)
            {
                _connections.RemoveConnectorConnections(pointer.Connector);
                return;
            }

            if (pointer.Kind == HitKind.None && _board.Contains(pointer.GroundPoint))
            {
                _spawner.Spawn(pointer.GroundPoint);
            }
        }
    }
}
