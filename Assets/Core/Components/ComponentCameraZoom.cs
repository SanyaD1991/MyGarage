using Cinemachine;
using System;
using System.Collections;
using UnityEngine;

public class ComponentCameraZoom : MonoBehaviour
{
    [SerializeField] private float _speed = 4f;
    [SerializeField] private VirtualCamera[] _virtualCamera;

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
#if UNITY_ANDROID
        _controls.Player.SecondaryTouchContact.started += _ => ZoomStart();
        _controls.Player.SecondaryTouchContact.canceled += _ => ZoomEnd();
#endif
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        _controls.Player.Scrollwheel.started += _ => ZoomScroll();
       // _controls.Player.Scrollwheel.performed += x => mouseScrollY = x.ReadValue<float>();
#endif
    }

    public void ResetZoom()
    {
        foreach (var camera in _virtualCamera)
        {
            camera.Reset();
        }       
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
        float Max = 40;
        float Min = 15;
        CinemachineVirtualCamera activeVirtualCamera = new();
        foreach (var camera in _virtualCamera)
        {
            if (camera.GetvirtualCamera.gameObject.activeSelf)
            {
                activeVirtualCamera = camera.GetvirtualCamera;
                Max = camera.GetMaxZoom;
                Min = camera.GetMinZoom;
                break;
            }
        }


        while (true)
        {
            distance = Vector2.Distance(_controls.Player.PrimaryFingerPosition.ReadValue<Vector2>(),
                _controls.Player.SecondaryFinderPosition.ReadValue<Vector2>());

            if (distance > previusDistance)
            {
                activeVirtualCamera.m_Lens.FieldOfView--;            
            }
            else if (distance < previusDistance)
            {
                activeVirtualCamera.m_Lens.FieldOfView++;            
            }

            activeVirtualCamera.m_Lens.FieldOfView = Mathf.Clamp(activeVirtualCamera.m_Lens.FieldOfView, Min, Max);

            previusDistance = distance;
            yield return null;
        }
    }

    private void ZoomScroll()
    {
        float Max = 40;
        float Min = 15;
        CinemachineVirtualCamera activeVirtualCamera = new();
        foreach (var camera in _virtualCamera)
        {
            if (camera.GetvirtualCamera.gameObject.activeSelf)
            {
                activeVirtualCamera = camera.GetvirtualCamera;
                Max = camera.GetMaxZoom;
                Min = camera.GetMinZoom;
                break;
            }
        }

        if (_controls.Player.Scrollwheel.ReadValue<float>() > 0)
        {
            activeVirtualCamera.m_Lens.FieldOfView--;
        }
        else
        {
            activeVirtualCamera.m_Lens.FieldOfView++;
        }

        activeVirtualCamera.m_Lens.FieldOfView = Mathf.Clamp(activeVirtualCamera.m_Lens.FieldOfView, Min, Max);
    }

    [Serializable]
    private struct VirtualCamera
    {
       [SerializeField] private CinemachineVirtualCamera _virtualCamera;
       [SerializeField] private float _DefaultZoom;
       [SerializeField] private float _MaxZoom;
       [SerializeField] private float _MinZoom;

        public CinemachineVirtualCamera GetvirtualCamera => _virtualCamera;
        public void Reset()
        {
            _virtualCamera.m_Lens.FieldOfView = _DefaultZoom;
        }
        public float GetMaxZoom => _MaxZoom;
        public float GetMinZoom => _MinZoom;

    }
   


}
