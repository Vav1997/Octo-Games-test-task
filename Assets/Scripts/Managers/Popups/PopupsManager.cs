using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using AddressableManagement;
using Cysharp.Threading.Tasks;
using DG.Tweening;

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Managers {
    public class PopupsManager {


        private readonly AssetProvider.Factory _assetProviderFactory;

        private readonly Queue<PopupQueueItem> _queue;
        private PopupQueueItem _queueItem;
        private RectTransform _container;
        private Image _dimmer;
        private BasePopup _currentPopup;
        private bool _isProcessingPopup;

        public PopupsManager(AssetProvider.Factory assetProviderFactory) {
            _assetProviderFactory = assetProviderFactory;

            var popups = GameObject.Find("Popups");
            _container = popups.transform.GetChild(1).GetComponent<RectTransform>();
            _dimmer = popups.transform.GetChild(0).GetComponent<Image>();
            _queue = new Queue<PopupQueueItem>();
        }

        public class PopupQueueItem {
            public string path;
            public IViewDataContainer dataContainer;
            public AssetProvider provider;
            public bool dim;
            public bool tapOutClose;
        }

        public void ShowPopup<T>(bool dim = true, bool tapOutClose = true, IViewDataContainer dataContainer = null)
            where T : BasePopup {

            var queueItem = new PopupQueueItem() {
                provider = _assetProviderFactory.Create(),
                path = typeof(T).Name.PopupsPath(),
                dataContainer = dataContainer,
                tapOutClose = tapOutClose,
                dim = dim
            };

            if(_queueItem.IsNull()) {
                ShowPopup(queueItem);
                return;
            }

            _queue.Enqueue(queueItem);
        }

        private async void ShowPopup(PopupQueueItem queueItem){
            try {
                EventSystemManager.Instance.TurnOff();
                _queueItem = queueItem;

                var prefab = await queueItem.provider.GetPrefabAsync(queueItem.path);
                var basePopup = Object.Instantiate(prefab, _container).GetComponent<BasePopup>();
                _dimmer.enabled = true;
                _dimmer.DOFade(.4f, .4f);
                _currentPopup = basePopup;
                _currentPopup.TapOutClose = queueItem.tapOutClose;
                _currentPopup.Initialize(queueItem.dataContainer);
                _currentPopup.Show();
            }
            catch(Exception ex) {
                Debug.LogError($"Failed to show popup of type {queueItem.path}: {ex.Message}");
            }
            finally {
                EventSystemManager.Instance.TurnOn();
            }
        }

        public async void HidePopup() {
            try {
                if(_currentPopup.IsNull()) {
                    return;
                }

                EventSystemManager.Instance.TurnOff();
                await _currentPopup.HideAsync();
                Object.Destroy(_currentPopup.gameObject);
                _queueItem.provider.Dispose();

                _currentPopup = null;
                _queueItem = null;

                if(_queue.Count == 0) {
                    _dimmer.DOFade(0f, .4f).OnComplete(() => {
                        _dimmer.enabled = false;
                    });
                    return;
                }

                var queueItem = _queue.Dequeue();
                ShowPopup(queueItem);
            }
            catch(Exception ex) {
                Debug.LogError($"Failed to hide popup: {ex.Message}");
            }
            finally {
                EventSystemManager.Instance.TurnOn();
            }            
        }
    }
}
