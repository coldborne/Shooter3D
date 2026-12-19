using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private Transform _spawnPoint;

    public void Spawn(float speed)
    {
        Projectile projectile = Instantiate(_prefab, _spawnPoint.position, _spawnPoint.rotation);

        projectile.Init(_spawnPoint.forward * speed);
    }
}
