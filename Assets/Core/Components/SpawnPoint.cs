using Core.Data;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Core.Components
{
    public class SpawnPoint : MonoBehaviour
    {
        [SerializeField] ItemTag _tag;
        private AsyncOperationHandle<GameObject> _handle;
        public ItemTag GetTag => _tag;


        public void DestroyChild()
        {
            foreach (Transform child in transform) Destroy(child.gameObject);
            
            if (_handle.IsValid())
            {
                Addressables.Release(_handle);
            }
        }

        public void AddHandle(AsyncOperationHandle<GameObject> handle)
        {
            _handle = handle;
        }
    }
}
