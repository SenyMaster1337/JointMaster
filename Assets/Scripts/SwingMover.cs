using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SwingMover : MonoBehaviour
{
    [SerializeField] private float _forceMultiplier = 1.5f;

    private PlayerInput _playerInput;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _playerInput = new PlayerInput();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _playerInput.Enable();
        _playerInput.Object.Swing.performed += OnMove;
    }

    private void OnDisable()
    {
        _playerInput.Disable();
        _playerInput.Object.Swing.performed -= OnMove;
    }

    private void OnMove(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        Move();
    }

    private void Move()
    {
        _rigidbody.AddForce(Vector3.forward * _forceMultiplier, ForceMode.Impulse);
    }
}
