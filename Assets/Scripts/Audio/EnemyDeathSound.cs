using UnityEngine;

public class EnemyDeathSound : MonoBehaviour
{
    [SerializeField] private Enemy _enemy;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _deathSound;

    private void OnEnable()
    {
        _enemy.Died += PlayDeath;
    }

    private void OnDisable()
    {
        _enemy.Died -= PlayDeath;
    }

    private void PlayDeath(Enemy enemy)
    {
        _audioSource.transform.SetParent(null, true);
        _audioSource.PlayOneShot(_deathSound);
        Destroy(_audioSource.gameObject, _deathSound.length);
    }
}
