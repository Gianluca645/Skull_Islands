/*
- PlayerFollowCamera (primera persona): Priority fija = 10
- ThirdPersonCamera  (tercera persona): Priority 20 (activa) o 0 (inactiva)
 */

using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    CinemachineCamera _thirdPersonCamera;

    bool _isToggled;   // true = tercera persona activa

    void Start()
    {
        _thirdPersonCamera.Priority = 0;   // Empezamos en primera persona
        _isToggled = false;
    }

    public void OnCamera(InputValue value)
    {
        if (!value.isPressed) return;

        if (!_isToggled)
        {
            _thirdPersonCamera.Priority = 20;
            _isToggled = true;
        }
        else
        {
            _thirdPersonCamera.Priority = 0;
            _isToggled = false;
        }
    }
}
