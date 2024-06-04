using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


namespace Core.Components
{
    public class ComponentCameraRotation : MonoBehaviour
    {
        [SerializeField] private Transform _cinemachineCameraTarget;      
        [Range(0.0f, 0.5f)]
        [SerializeField] private float _intensityRotation = 0.5f;
        [SerializeField] private float _topClamp = 70.0f;
        [SerializeField] private float _bottomClamp = -30.0f;      
       
        private float cinemachineTargetYaw;
        private float cinemachineTargetPitch;

        private Vector2 look;
        private bool isPress;

        private void Start()
        {
            SetVectorLook(new Vector2(0.1f, 0));
            CameraRotation();
        }

        private void LateUpdate()
        {
            CameraRotation();
        }      

        private void CameraRotation()
        {
            if (!IsPointerOverUIObject() && isPress)
            {
                cinemachineTargetYaw += look.x;
                cinemachineTargetPitch += look.y * -1;

                cinemachineTargetYaw = ClampAngle(cinemachineTargetYaw, float.MinValue, float.MaxValue);
                cinemachineTargetPitch = ClampAngle(cinemachineTargetPitch, _bottomClamp, _topClamp);

                _cinemachineCameraTarget.transform.rotation = Quaternion.Euler(cinemachineTargetPitch, cinemachineTargetYaw, 0.0f);
            }            
        }

        private float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);           
        }

        public void SetVectorLook(Vector2 vectorLook)
        {
            look = vectorLook * _intensityRotation;            
        }

        public void SetBool(bool press)
        {
            isPress = press;
        }

        //необычное решение сделать игнор вращения камеры когда скролем по UI
        private bool IsPointerOverUIObject()
        {
            return EventSystem.current.IsPointerOverGameObject();
        }

    }   
}
