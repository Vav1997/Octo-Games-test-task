using AddressableManagement;
using Managers;
using Zenject;

namespace Assets.Scripts {
    public class SceneContextInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.Bind<AddressableService>().AsSingle().NonLazy();
            Container.BindFactory<AssetProvider, AssetProvider.Factory>();
            BindServices();
            BindManagers();
            BindControllerFactories();
            BindControllers();
        }

        private void BindServices() {

        }

        private void BindManagers() {

            Container.Bind<PopupsManager>().AsCached().NonLazy();
        }

        private void BindControllerFactories() { }

        private void BindControllers() {
            Container.Bind<PopupsSceneController>().AsTransient();
            
        }
    }
}