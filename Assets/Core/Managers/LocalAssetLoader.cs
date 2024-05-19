using Cysharp.Threading.Tasks;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class LocalAssetLoader : MonoBehaviour
{
    [SerializeField] private GameObject _loadingUI;
    AsyncOperationHandle<SceneInstance> _sceneInstance;
    private void Start()
    {
       //StartCoroutine(LoadScene("Garage_2"));
    }

    protected async UniTask LoadScene(string name)
    {
        if(_sceneInstance.IsValid()) await UnloadScene();

        _loadingUI.SetActive(true);
        _sceneInstance = Addressables.LoadSceneAsync(name, LoadSceneMode.Additive);
        await _sceneInstance;

        if (_sceneInstance.Status == AsyncOperationStatus.Succeeded) _loadingUI.SetActive(false);
    }

    protected async UniTask UnloadScene()
    {
        AsyncOperationHandle<SceneInstance> handle = Addressables.UnloadSceneAsync(_sceneInstance);
        await handle;

        if (handle.Status == AsyncOperationStatus.Succeeded) _loadingUI.SetActive(false);
    }

    protected async UniTask<AsyncOperationHandle<GameObject>> LoadInternal(string assetId)
    {
        AsyncOperationHandle<GameObject> _handle = Addressables.LoadAssetAsync<GameObject>(assetId);
        return _handle;
    } 
}
