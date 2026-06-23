using UnityEngine;

namespace CrazyPawn
{
    public class Connection
    {
        private readonly Connector _a;
        private readonly Connector _b;
        private readonly ConnectionView _view;

        public Connection(Connector a, Connector b, ConnectionView view)
        {
            _a = a;
            _b = b;
            _view = view;
        }

        public bool Involves(Pawn pawn)
        {
            return _a.Owner == pawn || _b.Owner == pawn;
        }

        public bool Involves(Connector connector)
        {
            return _a == connector || _b == connector;
        }

        public bool Matches(Connector first, Connector second)
        {
            return (_a == first && _b == second) || (_a == second && _b == first);
        }

        public void Dispose()
        {
            if (_view != null)
            {
                Object.Destroy(_view.gameObject);
            }
        }
    }
}
