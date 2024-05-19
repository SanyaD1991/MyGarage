using Core.Data;
using UnityEngine;

namespace Core.Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/ObjectItemsDef", fileName = "ObjectItemsDef")]
    public class ObjectItemsDef : ScriptableObject
    {
        [SerializeField] private ItemTag _tag;
        [SerializeField] private ObjectItem[] _objects;

        public ObjectItem[] GetObject => _objects;
        public ItemTag GetTag => _tag;
    }
}
