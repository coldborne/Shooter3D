using UnityEngine;

[CreateAssetMenu(fileName = "Weapon Config", menuName = "Emoji Shooter/Weapon Config")]
public class WeaponConfig : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField] private Sprite _icon;

    [Header("Model")]
    [SerializeField] private GameObject _model;
    [SerializeField] private float _modelScale = 1f;
    [SerializeField] private Vector3 _modelRotation;
    [SerializeField] private Vector3 _muzzlePosition;

    [Header("Shooting")]
    [SerializeField] private float _projectileSpeed = 40f;
    [SerializeField] private float _cooldown = 0.3f;
    [SerializeField] private int _magazineSize = 30;
    [SerializeField] private float _reloadTime = 1.5f;

    public string Title => _title;
    public Sprite Icon => _icon;
    public GameObject Model => _model;
    public float ModelScale => _modelScale;
    public Vector3 ModelRotation => _modelRotation;
    public Vector3 MuzzlePosition => _muzzlePosition;
    public float ProjectileSpeed => _projectileSpeed;
    public float Cooldown => _cooldown;
    public int MagazineSize => _magazineSize;
    public float ReloadTime => _reloadTime;
}
