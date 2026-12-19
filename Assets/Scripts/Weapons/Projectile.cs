using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float _lifeTime = 5f;
    [SerializeField] private GameObject _model;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _surfaceSound;

    private Rigidbody _rigidbody;
    private Collider _collider;
    private Emotion _emotion;
    private float _lifeTimeLeft;
    private bool _isFlying;
    private bool _isLanded;
    private Vector3 _direction;

    public event Action<Projectile> Expired;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
    }

    private void Update()
    {
        if (_isFlying == false && _isLanded == false)
        {
            return;
        }

        _lifeTimeLeft -= Time.deltaTime;

        if (_lifeTimeLeft <= 0f)
        {
            Expire();
        }
    }

    private void OnDisable()
    {
        _isFlying = false;
        _isLanded = false;
        _rigidbody.isKinematic = false;
        _collider.enabled = true;
        _model.SetActive(true);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isFlying == false)
        {
            return;
        }

        AudioClip sound = Apply(collision.gameObject) ? _emotion.HitSound : _surfaceSound;
        Land(sound);
    }

    public void Init(Vector3 linearVelocity, Emotion emotion)
    {
        _rigidbody.linearVelocity = linearVelocity;
        _rigidbody.angularVelocity = Vector3.zero;

        _emotion = emotion;
        _direction = linearVelocity.normalized;
        _lifeTimeLeft = _lifeTime;
        _isFlying = true;
    }

    private bool Apply(GameObject target)
    {
        Hit hit = new Hit(_emotion.Amount, _direction, _emotion.Title, _emotion.Icon);

        if (_emotion.IsHealing)
        {
            if (target.TryGetComponent(out IHealable healable))
            {
                healable.TryHeal(hit);
                return true;
            }

            return false;
        }

        if (target.TryGetComponent(out IDamagable damagable))
        {
            damagable.TryTakeDamage(hit);
            return true;
        }

        return false;
    }

    private void Land(AudioClip sound)
    {
        _isFlying = false;
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.isKinematic = true;
        _collider.enabled = false;
        _model.SetActive(false);

        if (sound == null)
        {
            Expire();
            return;
        }

        _isLanded = true;
        _lifeTimeLeft = sound.length;
        _audioSource.PlayOneShot(sound);
    }

    private void Expire()
    {
        _isFlying = false;
        _isLanded = false;
        Expired?.Invoke(this);
    }
}
