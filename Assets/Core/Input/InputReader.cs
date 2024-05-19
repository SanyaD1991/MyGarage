using Core.Components;
using UnityEngine;
using UnityEngine.InputSystem;


namespace Core.Input
{
    public class InputReader : MonoBehaviour
    {
        [SerializeField] private ComponentCameraRotation _cameraRotation;
        public void OnLook(InputAction.CallbackContext context)
        {
            var look = context.ReadValue<Vector2>();
            _cameraRotation.SetVectorLook(look);
        }

      
        public void OnDrag(InputAction.CallbackContext context)
        {
           // cameraRotation.enabled = context.performed;
        }
    }
}
