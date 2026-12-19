using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Ammunition _ammunition;
    [SerializeField] private Transform _spawnPoint;

    public void Spawn(float speed)
    {
        Projectile projectile = _ammunition.Take(_spawnPoint.position, _spawnPoint.rotation);

        projectile.Init(_spawnPoint.forward * speed);
    }

    public void MoveSpawnPoint(Vector3 localPosition)
    {
        _spawnPoint.localPosition = localPosition;
    }
}
