using UnityEngine;
using Zenject;

namespace CrazyPawn
{
    public class CrazyPawnInstaller : MonoInstaller
    {
        [SerializeField] private CrazyPawnSettings _settings;
        [SerializeField] private CrazyPawnExtraSettings _extraSettings;
        [SerializeField] private Camera _camera;

        public override void InstallBindings()
        {
            Container.BindInstance(_settings);
            Container.BindInstance(_extraSettings);
            Container.BindInstance(_camera);
        }
    }
}
