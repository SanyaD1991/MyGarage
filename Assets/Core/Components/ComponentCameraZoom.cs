using Cinemachine;
using System.Collections;
using UnityEngine;

public class ComponentCameraZoom : MonoBehaviour
{
    [SerializeField] private float _speed = 4f;
    [SerializeField] private CinemachineVirtualCamera _virtualCamera;
    
    private InputPlayer _controls;
    private Coroutine _zoomCoroutine;
   
    private void Awake()
    {
        _controls = new InputPlayer();       
    }

    private void OnEnable()
    {
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

    private void Start()
    {
        _controls.Player.SecondaryTouchContact.started += _ => ZoomStart();
        _controls.Player.SecondaryTouchContact.canceled += _ => ZoomEnd();        
    }

    public void ResetZoom()
    {
        _virtualCamera.m_Lens.FieldOfView = 40;
    }

    private void ZoomStart()
    {
        _zoomCoroutine = StartCoroutine(ZoomDetection());
    }
    private void ZoomEnd()
    {
        StopCoroutine(_zoomCoroutine);
    }

    private IEnumerator ZoomDetection()
    {
        float previusDistance = 0f;
        float distance = 0f;

        while (true)
        {
            distance = Vector2.Distance(_controls.Player.PrimaryFingerPosition.ReadValue<Vector2>(), 
                _controls.Player.SecondaryFinderPosition.ReadValue<Vector2>());

            if(distance > previusDistance)
            {
                _virtualCamera.m_Lens.FieldOfView --;
                _virtualCamera.m_Lens.FieldOfView = Mathf.Clamp(_virtualCamera.m_Lens.FieldOfView, 15f, 40f);
            }
            else if (distance < previusDistance)
            {
                _virtualCamera.m_Lens.FieldOfView ++;
                _virtualCamera.m_Lens.FieldOfView = Mathf.Clamp(_virtualCamera.m_Lens.FieldOfView, 15f, 40f);
            }

            previusDistance = distance;
            yield return null;
        }
    }
}
