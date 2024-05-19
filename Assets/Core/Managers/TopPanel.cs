using Core.Data;
using Core.Model.Definitions;
using Core.UI;
using UnityEngine;

namespace Core.Managers
{
    public class TopPanel : MonoBehaviour
    {
        [SerializeField] private Transform _contentLeft;
        [SerializeField] private Transform _contentRight;
        [SerializeField] private GameObject _btBack;
        [SerializeField] private IconUI _prefabBt;
        
        [SerializeField] private LabelUI _labelUI;//нужно исправить связь
       
        private MainCanvas _mainCanvas;
        private ListPlaceholder _activeUI;
        private void Awake()
        {
            ActiveRightContent(false);
            _mainCanvas = FindObjectOfType<MainCanvas>();
            CreateIcons(ItemTag.Garages);
        }

        public void CreatePlaceholder(ItemTag tag)
        {
            if(_activeUI != null) Destroy(_activeUI.gameObject);

            var ui = DefsFacade.I.PropertyUI.FirstUI(tag);
            _activeUI = Instantiate(ui, _mainCanvas.transform);
            _activeUI.transform.SetAsFirstSibling();
            _activeUI.Init(tag);
            Back(true);
        }

        public void CreateIcons(ItemTag tag)
        {
            var iconsGroup = DefsFacade.I.PropertyGroup.GetGroups;
            for (int i = 0; i < iconsGroup.Length; i++)
            {
                IconUI iconUI;
                if (iconsGroup[i].GetLocation == Location.Left)
                {
                    iconUI = Instantiate(_prefabBt, _contentLeft);
                }
                else
                {
                    iconUI = Instantiate(_prefabBt, _contentRight);
                }
               
                iconUI.SetData(iconsGroup[i].GetIcon, iconsGroup[i].GetTag, this);
                if (iconsGroup[i].GetTag == tag)
                {
                    iconUI.OnClick();
                    //_btBack.SetActive(false);
                    //_contentLeft.gameObject.SetActive(true);
                }
            }
        }

        public void Back(bool isActive)
        {
            _btBack.SetActive(isActive);
            _contentLeft.gameObject.SetActive(!isActive);
            if (!isActive)
            {
                Destroy(_activeUI.gameObject);
                _labelUI.MainProperty();
                CameraChanger.VirtualCamera.SwitchCamera(default);
            }

        }
        
        public void ActiveRightContent(bool isActive)
        {
            _contentRight.gameObject.SetActive(isActive);
        }
    }
}
