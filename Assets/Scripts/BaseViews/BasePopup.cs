using System.Collections.Generic;
using Assets.Scripts.BaseView;
using UnityEngine;

public abstract class BasePopup : BaseView, IInitializeableView, IDeInitializeableView
{

    //TODO check the tapOutClose functionality, not sure it's working as intended
    private bool _tapOutClose;
    public bool TapOutClose
    {
        get => _tapOutClose;
        set => _tapOutClose = value;
    }

    public abstract void Initialize(IViewDataContainer dataContainer = null);

    public abstract void DeInitialize();


    private void OnDestroy()
    {
        DeInitialize();
    }
}