using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Attacker))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float _lifeTime = 5f;
    private Rigidbody _rigidbody;
    private Attacker _attacker;

    private float _lifeTimeLeft;
    private bool _isFlying;
    private Vector3 _direction;

    public event Action<Projectile> Expired;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _attacker = GetComponent<Attacker>();
    }

    private void Update()
    {
        if (_isFlying == false)
        {
            return;
        }

        _lifeTimeLeft -= Time.deltaTime;

        if (_lifeTimeLeft <= 0f)
        {
            Expire();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isFlying == false)
        {
            return;
        }

        if (collision.gameObject.TryGetComponent(out IDamagable target))
        {
            _attacker.Attack(target, _direction);
        }

        Expire();
    }

    public void Init(Vector3 linearVelocity)
    {
        _rigidbody.linearVelocity = linearVelocity;
        _rigidbody.angularVelocity = Vector3.zero;
        _direction = linearVelocity.normalized;

        _lifeTimeLeft = _lifeTime;
        _isFlying = true;
    }

    private void Expire()
    {
        _isFlying = false;
        Expired?.Invoke(this);
    }
}
