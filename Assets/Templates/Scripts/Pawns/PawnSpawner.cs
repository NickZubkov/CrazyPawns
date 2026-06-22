using Zenject;

namespace CrazyPawn
{
    public class PawnSpawner : IInitializable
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
            for (int i = 0; i < _settings.InitialPawnCount; i++)
            {
                Pawn pawn = _factory.Create();
                pawn.Position = GeometryUtils.RandomPointInDisk(_settings.InitialZoneRadius);
                _registry.Add(pawn);
            }
        }
    }
}
