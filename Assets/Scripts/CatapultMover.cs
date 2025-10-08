using UnityEngine;

public class CatapultMover : MonoBehaviour
{
    [SerializeField] private SpringJoint springJoint;
    [SerializeField] private float _liftForce = 5f;
    [SerializeField] private float _descendForce = 0.2f;

    private PlayerInput _playerInput;

    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        _playerInput.Enable();
        _playerInput.Object.LiftSpoon.performed += OnLift;
        _playerInput.Object.DescendSpoon.performed += OnDescend;
    }

    private void OnDisable()
    {
        _playerInput.Disable();
        _playerInput.Object.LiftSpoon.performed -= OnLift;
        _playerInput.Object.DescendSpoon.performed -= OnDescend;
    }

    private void OnLift(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        Lift();
    }

    private void OnDescend(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        Descend();
    }

    private void Lift()
    {
        springJoint.spring = _liftForce;
        UpdateForcedRigidbody();
    }

    private void Descend()
    {
        springJoint.spring = _descendForce;
        UpdateForcedRigidbody();
    }

    private void UpdateForcedRigidbody()
    {
        Rigidbody temp = springJoint.connectedBody;
        springJoint.connectedBody = null;
        springJoint.connectedBody = temp;
    }
}
