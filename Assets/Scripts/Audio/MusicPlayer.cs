using System.Collections;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private Game _game;
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _stingSource;
    [SerializeField] private AudioClip _music;
    [SerializeField] private AudioClip _defeatSound;
    [SerializeField] private float _fadeDuration = 1.2f;

    private void OnEnable()
    {
        _game.Ended += PlayDefeat;
    }

    private void OnDisable()
    {
        _game.Ended -= PlayDefeat;
    }

    private void Start()
    {
        _musicSource.clip = _music;
        _musicSource.loop = true;
        _musicSource.Play();
    }

    private void PlayDefeat()
    {
        _stingSource.PlayOneShot(_defeatSound);
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startVolume = _musicSource.volume;
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / _fadeDuration);
            yield return null;
        }

        _musicSource.Stop();
    }
}
