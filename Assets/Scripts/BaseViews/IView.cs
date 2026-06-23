
using System;

public interface IView {
    void Show(Action beforeShow = null, Action afterShow = null);

    void Hide(Action beforeHide = null, Action afterHide = null);
}
