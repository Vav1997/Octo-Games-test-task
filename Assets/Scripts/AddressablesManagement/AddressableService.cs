using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Utilities;

namespace AddressableManagement {
    public class AddressableService {

        private readonly string _preDownloadLabel = "pre-download";

        private bool _initializationInProgress;
        private bool _isDownloadInProgress;

        private bool _isReadyToLoadAssets => !_initializationInProgress && !_isDownloadInProgress;
        public bool IsReadyToLoadAssets => _isReadyToLoadAssets;

        public async UniTask Initialize() {
            _initializationInProgress = true;
            try {
                await Addressables.InitializeAsync(true).Task;
                await Addressables.CheckForCatalogUpdates(true).Task;
            }
            catch(Exception exception) {
                Debug.LogError($"Initialization failed: {exception}");
            }
            finally {
                _initializationInProgress = false;
            }

            _isDownloadInProgress = true;

            try {
                var locationsHandle = Addressables.LoadResourceLocationsAsync(_preDownloadLabel);
                await locationsHandle.Task;

                if(locationsHandle.Status == AsyncOperationStatus.Succeeded && locationsHandle.Result.NotNull() && locationsHandle.Result.Count > 0) {
                    var downloadHandle = Addressables.DownloadDependenciesAsync(locationsHandle.Result, false);

                    await downloadHandle.Task;

                    Addressables.Release(downloadHandle);
                }
                else if(locationsHandle.Status == AsyncOperationStatus.Succeeded && (locationsHandle.Result.IsNull() || locationsHandle.Result.Count == 0)) {
                    Debug.LogWarning("No assets found with the label: " + _preDownloadLabel);
                }
                else {
                    Debug.LogError("Failed to load resource locations for label: " + _preDownloadLabel);
                }

                Addressables.Release(locationsHandle);
            }
            catch(Exception exception) {
                Debug.LogError($"Download failed: {exception}");
            }
            finally {
                _isDownloadInProgress = false;
            }
        }
    }
}
