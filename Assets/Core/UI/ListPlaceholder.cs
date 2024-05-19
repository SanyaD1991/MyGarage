using Core.Data;
using Core.Managers;
using Core.Model.Definitions;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI
{
    public class ListPlaceholder : MonoBehaviour
    {
        [SerializeField] private Transform _content;
        [SerializeField] private ItemUI _prefab;       
        [SerializeField] private Scrollbar _scroll;

        private ItemUI _activeItem;
        private SpawnManager _spawnManager;
        private LabelUI _label;
        private DataUpgrade _dataUIBar;
        private DataU _data = new();

        private void Awake()
        {
            _spawnManager = FindObjectOfType<SpawnManager>();
            _label = FindObjectOfType<LabelUI>();         
        }
      
        //Возможно не корректно
        public void OnChange(ItemUI item, bool isSaveData = true)
        {         
           if (_activeItem != null) _activeItem.OnDeselection();        
           _activeItem = item;
           _activeItem.OnSelect();
         

            if (isSaveData)
            {
                FindDataUpgrade(item.GetTag);
                if(_scroll != null)
                {
                    _data.SetData(item.Id, (float)Math.Round(_scroll.value, 2), item.GetTag);
                }
                else
                {
                    _data.SetData(item.Id, 0, item.GetTag);
                }
                
                _dataUIBar.AddData(_data);
            }
            else
            {
                if (_scroll != null) _scroll.value -= _data.Value;
            }

            if (_label != null) 
            {
                if (item.GetTag != ItemTag.Garages)
                {
                    _label.CreateIconsPropertyUI(item);
                }
                else
                {
                    if (isSaveData)
                    {
                        TopPanel top = FindObjectOfType<TopPanel>();
                        top.Back(false);
                    }
                }
            }
        }

        public void Init(ItemTag tag)
        {           
            bool isChange = false;            
            if (FindDataUpgrade(tag))
            {
               _data = _dataUIBar.FindData(tag);
               isChange = true;
            }

            ObjectItem[] items = DefsFacade.I.GetObject(tag);
           
            for (int i = 0; i < items.Length; i++)
            {
                var itemUI = Instantiate(_prefab, _content);
                itemUI.SetData(items[i], this, _spawnManager, tag, i);
                
                if (isChange && i == _data.Id)
                {
                    OnChange(itemUI, false);                  
                }
            }
        }

        private bool FindDataUpgrade(ItemTag tag)
        {
            if (_dataUIBar == null)
            {
                DataUpgrade[] dataUpgrads = FindObjectsOfType<DataUpgrade>();
                for (int i = 0; i < dataUpgrads.Length; i++)
                {
                    if (dataUpgrads[i].FindTag(tag))
                    {
                        _dataUIBar = dataUpgrads[i];
                        return true;
                    }
                }
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
