using UnityEngine;
using Zenject;

namespace CrazyPawn
{
    public class CrazyPawnInstaller : MonoInstaller
    {
        [SerializeField] private CrazyPawnSettings _settings;
        [SerializeField] private CrazyPawnExtraSettings _extraSettings;
        [SerializeField] private Camera _camera;
        [SerializeField] private GameObject _pawnPrefab;

        public override void InstallBindings()
        {
            Container.BindInstance(_settings);
            Container.BindInstance(_extraSettings);
            Container.BindInstance(_camera);

            Container.BindFactory<Pawn, PawnFactory>()
                .FromComponentInNewPrefab(_pawnPrefab)
                .UnderTransformGroup("Pawns");

            Container.BindInterfacesAndSelfTo<InputService>().AsSingle();
            Container.BindInterfacesTo<BoardModel>().AsSingle();

            Container.BindInterfacesAndSelfTo<PawnRegistry>().AsSingle();
            Container.BindInterfacesAndSelfTo<PawnSpawner>().AsSingle();
            Container.BindInterfacesAndSelfTo<PawnDragSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<RightClickSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<ConnectionService>().AsSingle();
            Container.BindInterfacesAndSelfTo<BoardBuilder>().AsSingle();

            Container.BindFactory<ConnectionView, ConnectionViewFactory>()
                .FromNewComponentOnNewGameObject()
                .UnderTransformGroup("Connections");
        }
    }
}
