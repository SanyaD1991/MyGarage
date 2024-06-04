using UnityEngine;

namespace Core.Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/ObjectItem", fileName = "ObjectItem")]
    public class ObjectItem : ScriptableObject
    {      
        [SerializeField] private string _name;
        [SerializeField] private string _id;
        [SerializeField] private Sprite _icon;
        [SerializeField] private bool _isBlock;
      
       
        [SerializeField] private PropertyCar[] _properties;

        public string Name => _name;
        public string Id => _id;
        public bool IsVoid => string.IsNullOrEmpty(_id);
        public Sprite Icon => _icon;

        public bool isBlock => _isBlock;
   

        public PropertyCar[] GetPropertys => _properties;
    }
}
