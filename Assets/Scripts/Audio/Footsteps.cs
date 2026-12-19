using UnityEngine;

public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _clips;
    [SerializeField] private float _minPitch = 0.85f;
    [SerializeField] private float _maxPitch = 1.15f;

    private int _lastClipIndex = -1;

    public void Step()
    {
        int clipIndex = Random.Range(0, _clips.Length);

        if (_clips.Length > 1 && clipIndex == _lastClipIndex)
        {
            clipIndex = (clipIndex + 1) % _clips.Length;
        }

        _lastClipIndex = clipIndex;
        _audioSource.pitch = Random.Range(_minPitch, _maxPitch);
        _audioSource.PlayOneShot(_clips[clipIndex]);
    }
}
