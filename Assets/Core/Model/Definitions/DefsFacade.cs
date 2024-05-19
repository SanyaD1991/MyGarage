using Core.Data;
using System;
using UnityEngine;

namespace Core.Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/DefsFacade", fileName = "DefsFacade")]
    public class DefsFacade : ScriptableObject
    {
        [SerializeField] private PropertyDef _propertyCars; 
        [SerializeField] private PaletteDef _palette;
        [SerializeField] private UIDef _propertyUI;
        [SerializeField] private PropertyListGroup _propertyGroup;
        [SerializeField] private ObjectItemsDef[] _objects;
       

        public PropertyDef PropertyCars => _propertyCars;    
       
        public PaletteDef Palette => _palette;
        public UIDef PropertyUI => _propertyUI;
        public PropertyListGroup PropertyGroup => _propertyGroup;

        private static DefsFacade _instance;
        public static DefsFacade I => _instance == null ? LoadDef() : _instance;
        private static DefsFacade LoadDef()
        {
            return _instance = Resources.Load<DefsFacade>("DefsFacade");
        }
        public ObjectItem[] GetObject(ItemTag tag)
        {
            for (int i=0; i < _objects.Length; i++)
            {
                if (_objects[i].GetTag == tag)
                {
                    return _objects[i].GetObject;
                }
            }          
            return default;
        }

    }
}
