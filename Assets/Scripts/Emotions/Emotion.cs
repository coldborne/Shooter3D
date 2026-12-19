using UnityEngine;

[CreateAssetMenu(fileName = "Emotion", menuName = "Emoji Shooter/Emotion")]
public class Emotion : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField] private Sprite _icon;
    [SerializeField] private Projectile _projectile;
    [SerializeField] private int _amount = 10;
    [SerializeField] private bool _isHealing;
    [SerializeField] private AudioClip _shotSound;
    [SerializeField] private AudioClip _hitSound;

    public string Title => _title;
    public Sprite Icon => _icon;
    public Projectile Projectile => _projectile;
    public int Amount => _amount;
    public bool IsHealing => _isHealing;
    public AudioClip ShotSound => _shotSound;
    public AudioClip HitSound => _hitSound;
}
