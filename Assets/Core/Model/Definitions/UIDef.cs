using Core.Data;
using Core.UI;
using System;
using UnityEngine;

namespace Core.Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/PropertyUI", fileName = "PropertyUI")]
    public class UIDef : ScriptableObject
    {
        [SerializeField] private PropertyUI[] _objectsUI;      

        public PropertyUI[] GetObjectsUI => _objectsUI;

        public ListPlaceholder FirstUI(ItemTag itemTag)
        {
            foreach (var ui in _objectsUI)
            {
                if (ui.GetTag== itemTag)
                {
                    return ui.GetPlaceholder;
                }
            }
            return default;
        }
    }

    [Serializable]
    public struct PropertyUI
    {
        [SerializeField] private ItemTag _tag;
        [SerializeField] private ListPlaceholder _placeholder;

        public ItemTag GetTag => _tag;
        public ListPlaceholder GetPlaceholder => _placeholder;
    }
}
