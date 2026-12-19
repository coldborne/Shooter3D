using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponConfig _config;
    [SerializeField] private Transform _modelSocket;
    [SerializeField] private ProjectileSpawner _projectileSpawner;

    private GameObject _model;
    private float _nextShotTime;

    public event Action<WeaponConfig> Equipped;

    public WeaponConfig Config => _config;

    private void Awake()
    {
        foreach (Transform child in _modelSocket)
        {
            Destroy(child.gameObject);
        }

        if (_config != null)
        {
            Equip(_config);
        }
    }

    public void Equip(WeaponConfig config)
    {
        if (_model != null)
        {
            Destroy(_model);
        }

        _config = config;
        _model = Instantiate(config.Model, _modelSocket);
        _model.transform.localPosition = Vector3.zero;
        _model.transform.localRotation = Quaternion.Euler(config.ModelRotation);
        _model.transform.localScale = Vector3.one * config.ModelScale;
        LayerChanger.SetLayer(_model, gameObject.layer);

        _projectileSpawner.MoveSpawnPoint(config.MuzzlePosition);
        _nextShotTime = 0f;

        Equipped?.Invoke(config);
    }

    public bool TryShoot()
    {
        if (_config == null || Time.time < _nextShotTime)
        {
            return false;
        }

        _nextShotTime = Time.time + _config.Cooldown;
        _projectileSpawner.Spawn(_config.ProjectileSpeed);

        return true;
    }
}
