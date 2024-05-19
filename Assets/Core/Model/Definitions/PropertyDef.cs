using System;
using UnityEngine;


namespace Core.Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/PropertyDef", fileName = "PropertyDef")]
    [Serializable]
    public class PropertyDef : ScriptableObject
    {
        [SerializeField] private Property[] _properties;
        public Sprite GetIcon(string id)
        {
            for (int i = 0; i < _properties.Length; i++)
            {
                if (_properties[i].Id == id)
                {
                    return _properties[i].Icon;
                }
            }
            return default;
        }


#if UNITY_EDITOR
        public Property[] PropertyForEditor => _properties;
#endif
    }

    [Serializable]
    public struct Property
    {
        [SerializeField] private string _id;           
        [SerializeField] private Sprite _icon;

        public string Id => _id;
        public Sprite Icon => _icon;

    }    
}
