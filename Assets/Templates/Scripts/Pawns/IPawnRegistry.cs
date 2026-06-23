using System.Collections.Generic;
using UnityEngine;

namespace CrazyPawn
{
    public interface IPawnRegistry
    {
        public IReadOnlyList<Pawn> Pawns { get; }
        public void Add(Pawn pawn);
        public void Remove(Pawn pawn);
        public bool TryGetConnector(GameObject hitObject, out Connector connector);
        public bool TryGetBody(GameObject hitObject, out Pawn pawn);
        public IEnumerable<Connector> ConnectorsExcept(Pawn owner);
    }
}
