using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _clips;
    [SerializeField] private float _stepDistance = 1.4f;
    [SerializeField] private float _minSpeed = 0.3f;
    [SerializeField] private float _minPitch = 0.85f;
    [SerializeField] private float _maxPitch = 1.15f;

    private CharacterController _characterController;
    private float _distanceToStep;
    private int _lastClipIndex = -1;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _distanceToStep = _stepDistance * 0.5f;
    }

    private void Update()
    {
        Vector3 velocity = _characterController.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;

        if (speed < _minSpeed)
        {
            _distanceToStep = _stepDistance * 0.5f;
            return;
        }

        _distanceToStep -= speed * Time.deltaTime;

        if (_distanceToStep <= 0f)
        {
            _distanceToStep += _stepDistance;
            PlayStep();
        }
    }

    private void PlayStep()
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
