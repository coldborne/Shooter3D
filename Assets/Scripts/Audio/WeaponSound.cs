using UnityEngine;

public class WeaponSound : MonoBehaviour
{
    [SerializeField] private Weapon _weapon;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _reloadSound;

    private void OnEnable()
    {
        _weapon.Shot += PlayShot;
        _weapon.ReloadStarted += PlayReload;
    }

    private void OnDisable()
    {
        _weapon.Shot -= PlayShot;
        _weapon.ReloadStarted -= PlayReload;
    }

    private void PlayShot(Emotion emotion)
    {
        _audioSource.PlayOneShot(emotion.ShotSound);
    }

    private void PlayReload(float duration)
    {
        _audioSource.PlayOneShot(_reloadSound);
    }
}
