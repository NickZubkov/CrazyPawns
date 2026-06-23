using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

namespace CrazyPawn
{
    public class ConnectionService : IConnectionService, IInitializable, IDisposable
    {
        private enum State
        {
            Idle,
            Armed
        }

        private readonly IInputService _input;
        private readonly IPawnRegistry _registry;
        private readonly CrazyPawnSettings _settings;
        private readonly CrazyPawnExtraSettings _extraSettings;
        private readonly ConnectionViewFactory _connectionViewFactory;

        private readonly List<Connection> _connections = new List<Connection>();
        private readonly List<Connector> _highlighted = new List<Connector>();
        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        private State _state = State.Idle;
        private Connector _first;
        private PointerInfo _down;

        public ConnectionService(
            IInputService input,
            IPawnRegistry registry,
            CrazyPawnSettings settings,
            CrazyPawnExtraSettings extraSettings,
            ConnectionViewFactory connectionViewFactory)
        {
            _input = input;
            _registry = registry;
            _settings = settings;
            _extraSettings = extraSettings;
            _connectionViewFactory = connectionViewFactory;
        }

        public void Initialize()
        {
            _input.PointerDown
                .Subscribe(OnPointerDown)
                .AddTo(_disposables);

            _input.PointerUp
                .Subscribe(OnPointerUp)
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            _disposables.Dispose();

            for (var i = 0; i < _connections.Count; i++)
            {
                _connections[i].Dispose();
            }

            _connections.Clear();
        }

        public void RemovePawnConnections(Pawn pawn)
        {
            for (var i = _connections.Count - 1; i >= 0; i--)
            {
                if (_connections[i].Involves(pawn))
                {
                    _connections[i].Dispose();
                    _connections.RemoveAt(i);
                }
            }

            if (_first != null && _first.Owner == pawn)
            {
                Reset();
            }
        }

        public void RemoveConnectorConnections(Connector connector)
        {
            for (var i = _connections.Count - 1; i >= 0; i--)
            {
                if (_connections[i].Involves(connector))
                {
                    _connections[i].Dispose();
                    _connections.RemoveAt(i);
                }
            }
        }

        private void OnPointerDown(PointerInfo down)
        {
            _down = down;

            if (_state != State.Idle)
            {
                return;
            }

            if (down.Kind == HitKind.Connector)
            {
                _first = down.Connector;
                ApplyHighlight(_first.Owner);
            }
            else
            {
                _first = null;
            }
        }

        private void OnPointerUp(PointerInfo up)
        {
            var moved = Vector2.Distance(_down.ScreenPosition, up.ScreenPosition);
            var isDrag = moved > _extraSettings.DragThresholdPixels;

            if (_state == State.Idle)
            {
                if (_first == null)
                {
                    return;
                }

                if (isDrag)
                {
                    TryConnect(up);
                    Reset();
                }
                else
                {
                    _state = State.Armed;
                }

                return;
            }

            if (isDrag)
            {
                return;
            }

            TryConnect(up);
            Reset();
        }

        private void TryConnect(PointerInfo up)
        {
            if (_first == null || up.Kind != HitKind.Connector)
            {
                return;
            }

            var second = up.Connector;

            if (second == _first || second.Owner == _first.Owner)
            {
                return;
            }

            if (AlreadyConnected(_first, second))
            {
                return;
            }

            CreateConnection(_first, second);
        }

        private bool AlreadyConnected(Connector first, Connector second)
        {
            for (var i = 0; i < _connections.Count; i++)
            {
                if (_connections[i].Matches(first, second))
                {
                    return true;
                }
            }

            return false;
        }

        private void CreateConnection(Connector first, Connector second)
        {
            var view = _connectionViewFactory.Create();
            view.Bind(first, second);
            _connections.Add(new Connection(first, second, view));
        }

        private void ApplyHighlight(Pawn owner)
        {
            foreach (var connector in _registry.ConnectorsExcept(owner))
            {
                if (AlreadyConnected(_first, connector))
                {
                    continue;
                }

                connector.SetConnectionHighlight(_settings.ActiveConnectorMaterial);
                _highlighted.Add(connector);
            }
        }

        private void Reset()
        {
            for (var i = 0; i < _highlighted.Count; i++)
            {
                if (_highlighted[i] != null)
                {
                    _highlighted[i].ClearConnectionHighlight();
                }
            }

            _highlighted.Clear();
            _state = State.Idle;
            _first = null;
        }
    }
}
