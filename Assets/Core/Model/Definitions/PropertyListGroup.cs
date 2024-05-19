using Core.Data;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/PropertyGroup", fileName = "PropertyGroup")]
    public class PropertyListGroup : ScriptableObject
    {
        [SerializeField] private PropertyGroup[] _groups;

        public PropertyGroup[] GetGroups => _groups;
    }

    [Serializable]
    public struct PropertyGroup
    {
        [SerializeField] private ItemTag _tag;
        [SerializeField] private Sprite _icon;
        [SerializeField] private Location _location;
    

        public ItemTag GetTag => _tag;
        public Sprite GetIcon => _icon;
        public Location GetLocation => _location;
    }

    
}
