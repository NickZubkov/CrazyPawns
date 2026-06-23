using System.Collections.Generic;
using UnityEngine;

namespace CrazyPawn
{
    public class PawnRegistry : IPawnRegistry
    {
        private readonly List<Pawn> _pawns = new List<Pawn>();
        private readonly Dictionary<GameObject, Connector> _connectorByObject = new Dictionary<GameObject, Connector>();
        private readonly Dictionary<GameObject, Pawn> _pawnByBodyObject = new Dictionary<GameObject, Pawn>();

        public IReadOnlyList<Pawn> Pawns => _pawns;

        public void Add(Pawn pawn)
        {
            _pawns.Add(pawn);
            _pawnByBodyObject[pawn.BodyCollider.gameObject] = pawn;

            var connectors = pawn.Connectors;
            for (var i = 0; i < connectors.Count; i++)
            {
                _connectorByObject[connectors[i].gameObject] = connectors[i];
            }
        }

        public void Remove(Pawn pawn)
        {
            _pawns.Remove(pawn);
            _pawnByBodyObject.Remove(pawn.BodyCollider.gameObject);

            var connectors = pawn.Connectors;
            for (var i = 0; i < connectors.Count; i++)
            {
                _connectorByObject.Remove(connectors[i].gameObject);
            }
        }

        public bool TryGetConnector(GameObject hitObject, out Connector connector)
        {
            return _connectorByObject.TryGetValue(hitObject, out connector);
        }

        public bool TryGetBody(GameObject hitObject, out Pawn pawn)
        {
            return _pawnByBodyObject.TryGetValue(hitObject, out pawn);
        }

        public IEnumerable<Connector> ConnectorsExcept(Pawn owner)
        {
            for (var i = 0; i < _pawns.Count; i++)
            {
                var pawn = _pawns[i];
                if (pawn == owner)
                {
                    continue;
                }

                var connectors = pawn.Connectors;
                for (var j = 0; j < connectors.Count; j++)
                {
                    yield return connectors[j];
                }
            }
        }
    }
}
