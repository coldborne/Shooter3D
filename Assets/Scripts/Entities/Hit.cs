using UnityEngine;

public readonly struct Hit
{
    public readonly int Damage;
    public readonly Vector3 Direction;
    public readonly string Title;
    public readonly Sprite Icon;

    public Hit(int damage, Vector3 direction, string title, Sprite icon)
    {
        Damage = damage;
        Direction = direction;
        Title = title;
        Icon = icon;
    }
}
