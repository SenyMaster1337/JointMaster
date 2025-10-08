using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Projectile _projectile;
    [SerializeField] private SpawnPoint _spawnPoint;
    [SerializeField] private CollisionHandler _collisionHandler;

    private Projectile _tempProjectile;

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += ChangePosition;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ChangePosition;
    }

    private void Start()
    {
        Spawn();
    }

    private void ChangePosition()
    {
        _tempProjectile.ResetParameters();
        _tempProjectile.transform.position = _spawnPoint.transform.position;
    }

    private void Spawn()
    {
        _tempProjectile = Instantiate(_projectile);
    }
}
