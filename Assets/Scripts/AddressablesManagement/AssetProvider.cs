using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;

namespace AddressableManagement {
    public class AssetProvider : IDisposable {
        private readonly AddressableService _addressableService;

        private CancellationTokenSource _cancellationTokenSource;

        private bool _isDisposed;

        private List<AsyncOperationHandle> _handles = new();
        
        public AssetProvider(AddressableService addressableService) {
            _addressableService = addressableService;

            _cancellationTokenSource = new CancellationTokenSource();
        }
        
        public async Task<GameObject> GetPrefabAsync(string path) {
            if(_isDisposed) {
                return null;
            }

            await UniTask.WaitUntil(() => _addressableService.IsReadyToLoadAssets, cancellationToken: _cancellationTokenSource.Token);
            var handle = Addressables.LoadAssetAsync<GameObject>(path);
            _handles.Add(handle);

            return await handle.Task;
        }

        public async Task<T> GetPrefabAsync<T>(string path) where T : MonoBehaviour  {
            if(_isDisposed) {
                return null;
            }

            await UniTask.WaitUntil(() => _addressableService.IsReadyToLoadAssets, cancellationToken: _cancellationTokenSource.Token);
            var handle = Addressables.LoadAssetAsync<T>(path);
            _handles.Add(handle);

            return await handle.Task;
        }

        public async Task<List<Sprite>> GetSpritesAsync(List<string> paths) {
            if(_isDisposed) {
                return null;
            }

            await UniTask.WaitUntil(() => _addressableService.IsReadyToLoadAssets, cancellationToken: _cancellationTokenSource.Token);

            var resourceLocationsHandle = Addressables
                .LoadResourceLocationsAsync(paths, Addressables.MergeMode.Union,
                    typeof(Sprite));
            var resourceLocations = await resourceLocationsHandle.Task;

            var spritesHandle = Addressables.LoadAssetsAsync<Sprite>(resourceLocations,
                s => { },
                true);
            _handles.Add(spritesHandle);
            var sprites = await spritesHandle.Task;
            return sprites.ToList();
        }

        public async Task<Sprite> GetSpriteAsync(string path) {
            if(_isDisposed) {
                return null;
            }

            await UniTask.WaitUntil(() => _addressableService.IsReadyToLoadAssets, cancellationToken: _cancellationTokenSource.Token);

            var handle = Addressables.LoadAssetAsync<Sprite>(path);
            _handles.Add(handle);

            return await handle.Task;
        }
        
        public async Task<T> GetScriptableObjectAsync<T>(string path)
            where T : ScriptableObject {
            if(_isDisposed) {
                return null;
            }

            await UniTask.WaitUntil(() => _addressableService.IsReadyToLoadAssets, cancellationToken: _cancellationTokenSource.Token);

            var handle = Addressables.LoadAssetAsync<T>(path);
            _handles.Add(handle);

            return await handle.Task;
        }

        public void Dispose() {
            if(_isDisposed) {
                return;
            }

            _isDisposed = true;
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();

            try {
                foreach(var handle in _handles) {
                    Addressables.Release(handle);
                }
                _handles.Clear();
            }
            catch(Exception exception) {
                Debug.LogError($"Releasing handle for Asset Provider failed (Bug Presumably) {exception}");
            }
        }

        public class Factory : PlaceholderFactory<AssetProvider> { }
    }
}