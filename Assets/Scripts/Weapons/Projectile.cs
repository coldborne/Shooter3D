using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Attacker))]
public class Projectile : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private Attacker _attacker;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _attacker = GetComponent<Attacker>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out IDamagable target))
        {
            _attacker.Attack(target);
        }
    }

    public void Init(Vector3 linearVelocity, Vector3 rotation)
    {
        _rigidbody.linearVelocity = linearVelocity;
        transform.Rotate(rotation);
    }
}
