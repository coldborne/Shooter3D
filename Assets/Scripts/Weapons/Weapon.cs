using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private int _speed = 10;
    
    [SerializeField] private float _cooldown = 0.2f;
    [SerializeField] private ProjectileSpawner _projectileSpawner;

    private float _nextShotTime;

    public bool TryShoot()
    {
        if (Time.time < _nextShotTime)
        {
            return false;
        }
        
        _nextShotTime = Time.time + _cooldown;
        _projectileSpawner.Spawn(_speed);

        return true;
    }
}
