using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private int _damage;

    public bool Attack(IDamagable target)
    {
        return target.TryTakeDamage(_damage);
    }
}
