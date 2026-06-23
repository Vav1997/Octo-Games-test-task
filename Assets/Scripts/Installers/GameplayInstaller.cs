using System;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        BindManagers();
        
    }

    private void BindManagers()
    {
        Container.Bind<GameplayEntityManager>().AsSingle();
    }
}