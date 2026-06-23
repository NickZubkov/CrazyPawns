namespace CrazyPawn
{
    public interface IConnectionService
    {
        public void RemovePawnConnections(Pawn pawn);
        public void RemoveConnectorConnections(Connector connector);
    }
}
