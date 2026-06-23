using System.Collections.Generic;

public interface IPopupData : IViewDataContainer
{
    string Body { get; }
    List<PopupAction> Actions { get; }
}