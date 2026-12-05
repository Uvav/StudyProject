using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _lookSpeed = 20f;
    [SerializeField] private float _gravity = -10f; 
    private float _startSpeed;
    private CharacterController _controller;
    private Transform _camera;
    private float _pitch = 0f;

    
    private float _verticalVelocity = 0f;

    void Start()
    {
        _startSpeed = _speed;
        _controller = GetComponent<CharacterController>();
        _camera = GetComponentInChildren<Camera>().transform;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (_camera == null) return;

        
        Vector2 look = Mouse.current.delta.ReadValue() * _lookSpeed * Time.deltaTime;
        transform.Rotate(0, look.x, 0);
        _pitch = Mathf.Clamp(_pitch - look.y, -80f, 80f);
        _camera.localRotation = Quaternion.Euler(_pitch, 0, 0);

        
        Vector2 input = new Vector2(
            (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0),
            (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0)
        );

        Vector3 move = (transform.right * input.x + transform.forward * input.y);

        
        if (_controller.isGrounded)
        {
         
            _verticalVelocity = -2f;
        }
        else
        {
        
            _verticalVelocity += _gravity * Time.deltaTime;
        }

        
        move.y = _verticalVelocity;

        _controller.Move(move * _speed * Time.deltaTime);
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        _speed = _startSpeed * multiplier;
    }
}