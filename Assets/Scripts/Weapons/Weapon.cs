using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private int _speed = 10;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private ProjectileSpawner _projectileSpawner;

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonPressed += Shoot;
    }

    private void OnDisable()
    {
        _inputReader.LeftMouseButtonPressed -= Shoot;
    }

    private void Shoot()
    {
        _projectileSpawner.Spawn(Vector3.forward * _speed);
    }
}
