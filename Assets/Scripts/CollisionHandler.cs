using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CollisionHandler : MonoBehaviour
{
    private SphereCollider _boxCollider;

    public event Action CollisionDetected;    

    private void Awake()
    {
        _boxCollider = GetComponent<SphereCollider>();

        if (_boxCollider != null)
        {
            _boxCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Catapult catapult))
        {
            CollisionDetected?.Invoke();
        }
    }
}
