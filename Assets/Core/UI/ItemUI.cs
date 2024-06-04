using Core.Model.Definitions;
using Core.Data;
using UnityEngine;
using UnityEngine.UI;
using Core.Managers;

namespace Core.UI
{
    public class ItemUI : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image Border;
        [SerializeField] private Button _bt;
        [SerializeField] private Image _Block;
        private ObjectItem _item;
        private ListPlaceholder _listParent;
        private SpawnManager _spawnManager;
        private ItemTag _tag;
        private int _id;

        public ItemTag GetTag => _tag;
        public void SetData(ObjectItem item, ListPlaceholder parent, SpawnManager spawnManager, ItemTag tag, int id)
        {
            _item = item;        
            _listParent = parent;
            _spawnManager = spawnManager;
            _tag = tag;
            SetIcon();
            _id = id;

            if (item.isBlock)
            {
                _bt.interactable = false;
                _Block.enabled = true;
            }
        }

        public int Id => _id;
             
        public ObjectItem GetItem()
        {
            return _item;
        }

        public void OnSelect()
        {
            Border.color = DefsFacade.I.Palette.GetColor(ColorTag.Select);
            _bt.interactable = false;
        }

        public void OnDeselection()
        {
            Border.color = DefsFacade.I.Palette.GetColor(ColorTag.Default);
            _bt.interactable = true;
        }

        public async void OnClick(bool isLoadscene = false)
        {
            CameraChanger.VirtualCamera.SwitchCamera(_tag);
            if (isLoadscene)
            {
                await _spawnManager.InitScene(_item.Name);               
            }
            else
            {
                await _spawnManager.Init(_item.Name, _tag);
            }
            _listParent.OnChange(this);
        }
        private void SetIcon()
        {
            if (_item.Icon != null)
            {
                _icon.sprite = _item.Icon;
            }
        }
    }
}
