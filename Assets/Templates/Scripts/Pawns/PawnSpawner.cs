using UnityEngine;
using Zenject;

namespace CrazyPawn
{
    public class PawnSpawner : IPawnSpawner, IInitializable
    {
        private readonly PawnFactory _factory;
        private readonly CrazyPawnSettings _settings;
        private readonly IPawnRegistry _registry;

        public PawnSpawner(PawnFactory factory, CrazyPawnSettings settings, IPawnRegistry registry)
        {
            _factory = factory;
            _settings = settings;
            _registry = registry;
        }

        public void Initialize()
        {
            for (var i = 0; i < _settings.InitialPawnCount; i++)
            {
                Spawn(GeometryUtils.RandomPointInDisk(_settings.InitialZoneRadius));
            }
        }

        public Pawn Spawn(Vector3 position)
        {
            position.y = 0f;

            var pawn = _factory.Create();
            pawn.Position = position;
            _registry.Add(pawn);

            return pawn;
        }
    }
}
