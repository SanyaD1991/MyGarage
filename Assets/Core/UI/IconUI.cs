using Core.Data;
using Core.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI
{
    public class IconUI : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private ItemTag _tag;

        private TopPanel _topPanel;

        public ItemTag GetTag => _tag;
        public void SetData(Sprite icon, ItemTag tag, TopPanel topPanel)
        {
            _image.sprite = icon;
            _tag = tag;
            _topPanel = topPanel;
        }
        
        public void OnClick()
        {
            _topPanel.CreatePlaceholder(_tag);
        }
    }
}
