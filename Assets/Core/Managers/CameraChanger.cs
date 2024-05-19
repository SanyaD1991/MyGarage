using UnityEngine;
using Cinemachine;
using Core.Data;

namespace Core.Managers
{
    public class CameraChanger : MonoBehaviour
    {
        [SerializeField] CinemachineVirtualCamera[] _virtualsCamera;

        public static CameraChanger VirtualCamera;
       [SerializeField] private CinemachineVirtualCamera ActiveVirtualCamera;

        private void Awake()
        {
            VirtualCamera = this;
            EditVirtualCamera(0);
        }


        public void SwitchCamera(ItemTag tag)
        {
            switch (tag)
            {
                case ItemTag.Car:
                    EditVirtualCamera(1);
                    break;

                case ItemTag.Wheels:
                    EditVirtualCamera(2);
                    break;

                default:
                    EditVirtualCamera(0);
                    break;
            }
        }

        private void EditVirtualCamera(int value)
        {
            ActiveVirtualCamera?.gameObject.SetActive(false);
            ActiveVirtualCamera = _virtualsCamera[value];
            ActiveVirtualCamera.gameObject.SetActive(true);
        }
    }
}
