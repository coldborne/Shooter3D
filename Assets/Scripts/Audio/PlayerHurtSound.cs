using UnityEngine;

public class PlayerHurtSound : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hurtSound;

    private void OnEnable()
    {
        _player.Damaged += PlayHurt;
    }

    private void OnDisable()
    {
        _player.Damaged -= PlayHurt;
    }

    private void PlayHurt(Hit hit)
    {
        _audioSource.PlayOneShot(_hurtSound);
    }
}
