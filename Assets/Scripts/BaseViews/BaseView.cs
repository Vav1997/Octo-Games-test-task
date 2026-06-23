using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.BaseView {
    public abstract class BaseView : MonoBehaviour, IView {

        public virtual void Show(Action beforeShow = null, Action afterShow = null) {
            StartCoroutine(show(beforeShow, afterShow));
        }

        public virtual void Hide(Action beforeHide = null, Action afterHide = null) {
            StartCoroutine(hide(beforeHide, afterHide));
        }

        public async UniTask ShowAsync() {
            await show().ToUniTask(this);
        }

        public async UniTask HideAsync() {
            await hide().ToUniTask(this);
        }

        protected abstract IEnumerator show(Action beforeShow = null, Action afterShow = null);
        protected abstract IEnumerator hide(Action beforeHide = null, Action afterHide = null);

    }
}