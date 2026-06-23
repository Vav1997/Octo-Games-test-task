using JetBrains.Annotations;

public interface IInitializeableView {
    void Initialize([CanBeNull]IViewDataContainer dataContainer = null);
}

public interface IDeInitializeableView {
    void DeInitialize();
}

public interface IReInitializeableView {
    void ReInitialize([CanBeNull]IViewDataContainer dataContainer = null);
}
