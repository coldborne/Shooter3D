using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponConfig _config;
    [SerializeField] private Emotion _emotion;
    [SerializeField] private Transform _modelSocket;
    [SerializeField] private ProjectileSpawner _projectileSpawner;

    private GameObject _model;
    private float _nextShotTime;
    private int _ammoCount;
    private float _reloadTimeLeft;

    public event Action<WeaponConfig> Equipped;
    public event Action<int, int> AmmoChanged;
    public event Action<float> ReloadStarted;
    public event Action ReloadFinished;
    public event Action<Emotion> EmotionChanged;
    public event Action<Emotion> Shot;

    public WeaponConfig Config => _config;
    public Emotion Emotion => _emotion;
    public int AmmoCount => _ammoCount;
    public int MagazineSize => _config != null ? _config.MagazineSize : 0;
    public bool IsReloading => _reloadTimeLeft > 0f;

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

    private void Update()
    {
        if (IsReloading == false)
        {
            return;
        }

        _reloadTimeLeft -= Time.deltaTime;

        if (_reloadTimeLeft <= 0f)
        {
            FinishReload();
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
        _reloadTimeLeft = 0f;
        _ammoCount = config.MagazineSize;

        Equipped?.Invoke(config);
        AmmoChanged?.Invoke(_ammoCount, config.MagazineSize);
    }

    public bool TryShoot()
    {
        if (_config == null || _emotion == null || IsReloading || Time.time < _nextShotTime)
        {
            return false;
        }

        if (_ammoCount <= 0)
        {
            Reload();
            return false;
        }

        _nextShotTime = Time.time + _config.Cooldown;
        _projectileSpawner.Spawn(_config.ProjectileSpeed, _emotion);
        Shot?.Invoke(_emotion);
        _ammoCount--;
        AmmoChanged?.Invoke(_ammoCount, _config.MagazineSize);

        if (_ammoCount == 0)
        {
            Reload();
        }

        return true;
    }

    public void SetEmotion(Emotion emotion)
    {
        if (emotion == null || emotion == _emotion)
        {
            return;
        }

        _emotion = emotion;
        EmotionChanged?.Invoke(emotion);
    }

    public void Reload()
    {
        if (_config == null || IsReloading || _ammoCount == _config.MagazineSize)
        {
            return;
        }

        _reloadTimeLeft = _config.ReloadTime;
        ReloadStarted?.Invoke(_config.ReloadTime);
    }

    private void FinishReload()
    {
        _reloadTimeLeft = 0f;
        _ammoCount = _config.MagazineSize;
        AmmoChanged?.Invoke(_ammoCount, _config.MagazineSize);
        ReloadFinished?.Invoke();
    }
}
