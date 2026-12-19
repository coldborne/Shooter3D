using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private Transform _spawnPoint;

    public void Spawn(Vector3 velocity)
    {
        Projectile projectile = Instantiate(_prefab, _spawnPoint.position, Quaternion.identity);

        projectile.Init(velocity, _spawnPoint.forward);
    }
}
