using Core.Data;
using Core.Managers;
using Core.Model.Definitions;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace Core.UI
{
    public class LabelUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private Transform _characteristics;
        [SerializeField] private IconInfo _prefab;
        
        [SerializeField] private TopPanel _topPanel; //нужно исправить связь
        
        private List<IconInfo> _iconsInfo = new();
        private bool isActiveLabel;
        private ObjectItem _main;
        public void CreateIconsPropertyUI(ItemUI itemUI)
        {
            if (itemUI == null) return;
            if (_iconsInfo.Count > 0) DestroyAll();  
            
            ObjectItem item = itemUI.GetItem();

            if (itemUI.GetTag == ItemTag.Car) _main = item;

            CreateProperty(item);
        }

        private void DestroyAll()
        {
            foreach (IconInfo iconsInfo in _iconsInfo)
            {
                Destroy(iconsInfo.gameObject);
            }
            _iconsInfo.Clear();
        }

        private void ActiveLbel(string text)
        {
            _label.text = text;
            isActiveLabel = true;
            _topPanel.ActiveRightContent(true);
        }

        private void DeactivateLabel()
        {
            if (_iconsInfo.Count > 0) DestroyAll();
            _label.text = null;
            isActiveLabel = false;
        }

        private void CreateProperty(ObjectItem item)
        {
            foreach (PropertyCar property in item.GetPropertys)
            {
                IconInfo iconInfo = Instantiate(_prefab, _characteristics);
                iconInfo.SetData(property);
                _iconsInfo.Add(iconInfo);
            }

            ActiveLbel(item.Name);
        }

        public void MainProperty()
        {
            if (_iconsInfo.Count > 0) DestroyAll();
            if (_main != null) CreateProperty(_main);
        }
    }
}
