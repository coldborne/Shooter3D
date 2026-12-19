using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] private int _damage;
    [SerializeField] private string _title;
    [SerializeField] private Sprite _icon;

    public Sprite Icon => _icon;

    public bool Attack(IDamagable target, Vector3 direction)
    {
        return target.TryTakeDamage(new Hit(_damage, direction, _title, _icon));
    }
}
