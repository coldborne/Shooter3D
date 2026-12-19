using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Ammunition _ammunition;
    [SerializeField] private Transform _spawnPoint;

    public void Spawn(float speed, Emotion emotion)
    {
        Projectile projectile = _ammunition.Take(emotion, _spawnPoint.position, _spawnPoint.rotation);

        projectile.Init(_spawnPoint.forward * speed, emotion);
    }

    public void MoveSpawnPoint(Vector3 localPosition)
    {
        _spawnPoint.localPosition = localPosition;
    }
}
